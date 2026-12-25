using CargoTracking.Data;
using CargoTracking.DTOs;
using CargoTracking.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace CargoTracking.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ShipmentsController : ControllerBase
    {
        private readonly AppDataContext _context;
        public ShipmentsController(AppDataContext context)
        {
            _context = context;
        }

        // Giriş yapmış her kullanıcı gönderi oluşturabilir.
        [HttpPost]
        public async Task<IActionResult> Create(ShipmentCreateDTO dto)
        {
            var originCity = await _context.Cities.FindAsync(dto.OriginCityId);
            if (originCity == null)
                return BadRequest(new { Mesaj = "Çıkış şehri bulunamadı." });

            var destinationCity = await _context.Cities.FindAsync(dto.DestinationCityId);
            if (destinationCity == null)
                return BadRequest(new { Mesaj = "Varış şehri bulunamadı." });

            var now = DateTime.UtcNow;
            var shipment = new Shipment
            {
                TrackingNumber = await GenerateTrackingNumberAsync(),
                SenderName = dto.SenderName.Trim(),
                ReceiverName = dto.ReceiverName.Trim(),
                ReceiverAddress = dto.ReceiverAddress.Trim(),
                OriginCityId = originCity.Id,
                DestinationCityId = destinationCity.Id,
                CurrentStatus = ShipmentStatuses.Created,
                CreatedAt = now
            };
            shipment.Movements.Add(new ShipmentMovement
            {
                status = ShipmentStatuses.Created,
                LocationInfo = originCity.Name,
                OccurredAt = now
            });

            _context.Shipments.Add(shipment);
            await _context.SaveChangesAsync();

            var result = await GetTrackingAsync(shipment.TrackingNumber);
            return CreatedAtAction(nameof(GetByTrackingNumber),
                new { trackingNumber = shipment.TrackingNumber }, result);
        }

        // Takip numarasını bilen herkes giriş yapmadan sorgulayabilir.
        [AllowAnonymous]
        [HttpGet("{trackingNumber}")]
        public async Task<IActionResult> GetByTrackingNumber(string trackingNumber)
        {
            var result = await GetTrackingAsync(trackingNumber);
            if (result == null)
                return NotFound(new { Mesaj = "Gönderi bulunamadı." });

            return Ok(result);
        }

        // Hareket eklemek gönderinin durumunu da değiştirir, bu yüzden yalnızca Admin yapabilir.
        [Authorize(Roles = "Admin")]
        [HttpPost("{trackingNumber}/movements")]
        public async Task<IActionResult> AddMovement(string trackingNumber, ShipmentMovementCreateDTO dto)
        {
            if (!ShipmentStatuses.MovementStatuses.Contains(dto.Status))
                return BadRequest(new { Mesaj = "Geçersiz durum. Geçerli değerler: "
                    + string.Join(", ", ShipmentStatuses.MovementStatuses) });

            if (dto.Status == ShipmentStatuses.AtBranch && dto.BranchId == null)
                return BadRequest(new { Mesaj = "AtBranch durumu için BranchId zorunludur." });

            var shipment = await _context.Shipments
                .FirstOrDefaultAsync(s => s.TrackingNumber == trackingNumber);
            if (shipment == null)
                return NotFound(new { Mesaj = "Gönderi bulunamadı." });

            if (shipment.CurrentStatus == ShipmentStatuses.Delivered)
                return Conflict(new { Mesaj = "Teslim edilmiş gönderiye hareket eklenemez." });

            if (dto.BranchId.HasValue
                && !await _context.Branches.AnyAsync(b => b.Id == dto.BranchId.Value))
                return BadRequest(new { Mesaj = "Şube bulunamadı." });

            var now = DateTime.UtcNow;
            _context.ShipmentMovements.Add(new ShipmentMovement
            {
                ShipmentId = shipment.Id,
                status = dto.Status,
                LocationInfo = dto.LocationInfo.Trim(),
                OccurredAt = now
            });

            shipment.CurrentStatus = dto.Status;
            shipment.CurrentBranchId = dto.BranchId;
            if (dto.Status == ShipmentStatuses.Delivered)
                shipment.DeliveredAt = now;

            // Hareket ve durum tek SaveChanges ile, yani aynı transaction içinde yazılır.
            await _context.SaveChangesAsync();

            return Ok(await GetTrackingAsync(shipment.TrackingNumber));
        }

        private async Task<ShipmentTrackingDTO?> GetTrackingAsync(string trackingNumber)
        {
            return await _context.Shipments
                .AsNoTracking()
                .Where(s => s.TrackingNumber == trackingNumber)
                .Select(s => new ShipmentTrackingDTO
                {
                    TrackingNumber = s.TrackingNumber,
                    CurrentStatus = s.CurrentStatus,
                    OriginCity = _context.Cities
                        .Where(c => c.Id == s.OriginCityId).Select(c => c.Name).FirstOrDefault(),
                    DestinationCity = _context.Cities
                        .Where(c => c.Id == s.DestinationCityId).Select(c => c.Name).FirstOrDefault(),
                    CurrentBranch = _context.Branches
                        .Where(b => b.Id == s.CurrentBranchId).Select(b => b.Name).FirstOrDefault(),
                    CreatedAt = s.CreatedAt,
                    DeliveredAt = s.DeliveredAt,
                    Movements = s.Movements
                        .OrderBy(m => m.OccurredAt).ThenBy(m => m.Id)
                        .Select(m => new ShipmentMovementDTO
                        {
                            Status = m.status,
                            LocationInfo = m.LocationInfo,
                            OccurredAt = m.OccurredAt
                        }).ToList()
                })
                .FirstOrDefaultAsync();
        }

        // Sorgulama herkese açık olduğu için numara sıralı değil, tahmin edilemez biçimde üretilir.
        private async Task<string> GenerateTrackingNumberAsync()
        {
            string trackingNumber;
            do
            {
                trackingNumber = "CT" + RandomNumberGenerator.GetString("0123456789", 12);
            }
            while (await _context.Shipments.AnyAsync(s => s.TrackingNumber == trackingNumber));

            return trackingNumber;
        }
    }
}
