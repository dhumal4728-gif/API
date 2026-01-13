using Admin.Core.Application.Features.Admin.NewBranch.Commands;
using Admin.Core.Application.Features.Admin.NewBranch.Queries;
using Admin.Core.Application.Models.NewBranch;
using ClosedXML.Excel;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers.Admin
{
    [Route("api/newBranch")]
    [ApiController]
    public class NewBranchController : ControllerBase
    {
        private readonly IMediator _mediator;
        public NewBranchController(IMediator mediator) => _mediator = mediator;

        [HttpPost]
        [Route("addNewBranch")]
        public async Task<IActionResult> AddNewBranch(NewBranchModel branch)
        {
            var result = await _mediator.Send(new CreateNewBranchCommand()
            {
                model = branch,
            });

            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpPost]
        [Route("addNewBranchOtherDetails")]
        public async Task<IActionResult> AddNewBranchOtherDetails(NewBranchOtherDetailsModel branch)
        {
            var result = await _mediator.Send(new AddNewBranchOtherDetailsCommand()
            {
                model = branch,
                NewBranchId = branch.NewBranchId
            });

            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.IsSuccess);
        }

        [HttpPost]
        [Route("addNewBranchOwnerDetails")]
        public async Task<IActionResult> AddNewBranchOtherDetails(List<GodownOwnerDetailsModel> model, int newBranchId, int godownId, string createdBy)
        {
            var result = await _mediator.Send(new AddNewBranchOwnerDetailsCommand()
            {
                model = model,
                NewBranchId = newBranchId,
                GodownId = godownId,
                CreatedBy = createdBy
            });

            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.IsSuccess);
        }



        [HttpGet]
        [Route("getNewBranchList")]
        public async Task<IActionResult> GetNewBranchList(int approvalOfficerId, int adminOfficerId, int branchId)
        {
            var result = await _mediator.Send(new GetNewBranchListQuery()
            {
                ApprovalOfficerId = approvalOfficerId,
                AdminOfficerId = adminOfficerId,
                BranchId = branchId
            });

            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("GetUsersNewBranch")]
        public async Task<IActionResult> GetUsersNewBranch(string createdBy, bool isAdmin)
        {
            var result = await _mediator.Send(new GetUsersNewBranchQuery()
            {
                CreatedBy = createdBy,
                IsAdmin = isAdmin
            });

            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("GetDivisionalHeadApprovalListForNewBranchPrimary")]
        public async Task<IActionResult> GetDivisionalHeadApprovalListForNewBranchPrimary(string id)
        {
            var result = await _mediator.Send(new DivisionalHeadNewBranchApprovalListQuery()
            {
                Id = id,
            });

            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("GetAdminApprovalListForNewBranchPrimary")]
        public async Task<IActionResult> GetAdminApprovalListForNewBranchPrimary(string id)
        {
            var result = await _mediator.Send(new AdminNewBranchApprovalListQuery()
            {
                Id = id,
            });

            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }


        [HttpPost]
        [Route("approveRejectBranch")]
        public async Task<IActionResult> ApproveRejectNewBranch(ApproveRejectNewBranchCommand model)
        {
            var result = await _mediator.Send(model);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.IsSuccess);
        }

        [HttpPost]
        [Route("approveRejectReplaceGodownByGM")]
        public async Task<IActionResult> ApproveRejectReplaceGodownByGM(int godownid)
        {
            var result = await _mediator.Send(new UpdateGodownReplacementStatus() { GodownId = godownid });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.IsSuccess);
        }

        [HttpPost]
        [Route("HoldOrApproveRentBooking")]
        public async Task<IActionResult> HoldOrApproveRentBooking(int rentId, string status,string bookedBy,string currentOrExtra)
        {
            var result = await _mediator.Send(new HoldOrApproveRentBookingCommand() { RentId = rentId,Status= status ,BookedBy = bookedBy,CurrentOrExtra = currentOrExtra });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.IsSuccess);
        }

        [HttpGet]
        [Route("getNewBranchItemList")]
        public async Task<IActionResult> GetNewBranchItemList(string branchType)
        {
            var result = await _mediator.Send(new GetNewBranchItemListQuery() { BranchType = branchType });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpPost("upload-excel")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            var godownMap = new Dictionary<string, GodownDetailModel>();

            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream);
                using (var workbook = new XLWorkbook(stream))
                {
                    var worksheet = workbook.Worksheet(1);
                    var rows = worksheet.RangeUsed().RowsUsed().Skip(1); // Skip headers

                    try
                    {
                        int rowIndex = 2; // Starts from 2 because you are skipping header (first row)


                        foreach (var row in rows)
                        {
                           
                            int columnIndex = 0;

                            try
                            {
                                string branchName = row.Cell(1).GetString().Trim();
                              
                                string godownAddress = row.Cell(7).GetString();
                                string key = $"{branchName.Trim().ToLower()}|{godownAddress.Trim().ToLower()}";

                                GodownDetailModel godown = new GodownDetailModel();

                                if (!godownMap.ContainsKey(key))
                                {
                                    columnIndex = 46;
                                    godown.BranchName = row.Cell(1).GetString();

                                    columnIndex = 4;
                                    godown.BranchId = string.IsNullOrWhiteSpace(row.Cell(4).GetString()) ? 0 : int.Parse(row.Cell(4).GetString());

                                    columnIndex = 47;
                                    godown.RoomTypeId = string.IsNullOrWhiteSpace(row.Cell(47).GetString()) ? 0 : int.Parse(row.Cell(47).GetString());

                                    columnIndex = 46;
                                    godown.GodownType = row.Cell(46).GetString();

                                    columnIndex = 7;
                                    godown.GodownAddress = row.Cell(7).GetString();

                                    columnIndex = 62;
                                    godown.GodownCityId = string.IsNullOrWhiteSpace(row.Cell(62).GetString()) ? 0 : int.Parse(row.Cell(62).GetString());

                                    columnIndex = 60;
                                    godown.GodownDistrictId = string.IsNullOrWhiteSpace(row.Cell(60).GetString()) ? 0 : int.Parse(row.Cell(60).GetString());

                                    columnIndex = 58;
                                    godown.GodownStateId = string.IsNullOrWhiteSpace(row.Cell(58).GetString()) ? 0 : int.Parse(row.Cell(58).GetString());

                                    columnIndex = 64;
                                    //  godown.GodownPinCode = row.Cell(64).GetString();
                                    
                                    columnIndex = 65;
                                    godown.DescriptionOfPremises = row.Cell(65).GetString();

                                    columnIndex = 66;
                                    godown.IsDhakkaAvailable = row.Cell(66).GetString().ToLower() == "yes";

                                    columnIndex = 67;
                                    godown.IsGodownInsured = row.Cell(67).GetString().ToLower() == "yes";

                                    columnIndex = 68;
                                    godown.DepositAmount = string.IsNullOrWhiteSpace(row.Cell(68).GetValue<string>()) ? 0 : float.Parse(row.Cell(68).GetValue<string>());

                                    columnIndex = 87;
                                    godown.AggrementFromDate = row.Cell(87).GetString();

                                    columnIndex = 88;
                                    godown.AggrementToDate = row.Cell(88).GetString();

                                    columnIndex = 90;
                                    godown.RentType = row.Cell(90).GetString();

                                    columnIndex = 91;
                                    godown.RentAmountPerMonth = string.IsNullOrWhiteSpace(row.Cell(91).GetValue<string>()) ? 0 : float.Parse(row.Cell(91).GetValue<string>());

                                    columnIndex = 92;
                                    godown.RentPaymentDate = row.Cell(92).GetString();

                                    columnIndex = 98;
                                    godown.BuidUpArea = string.IsNullOrWhiteSpace(row.Cell(98).GetValue<string>()) ? 0 : int.Parse(row.Cell(98).GetValue<string>());

                                    columnIndex = 103;
                                    godown.FlooringId = string.IsNullOrWhiteSpace(row.Cell(103).GetString()) ? 0 : int.Parse(row.Cell(103).GetString());

                                    columnIndex = 96;
                                    godown.FrontSizeArea = string.IsNullOrWhiteSpace(row.Cell(96).GetString()) ? 0 : int.Parse(row.Cell(96).GetString());

                                    columnIndex = 99;
                                    godown.ParkingArea = string.IsNullOrWhiteSpace(row.Cell(99).GetValue<string>()) ? 0 : float.Parse(row.Cell(99).GetValue<string>());

                                    columnIndex = 102;
                                    godown.Structure = row.Cell(102).GetString();

                                    columnIndex = 101;
                                    godown.StructureId = string.IsNullOrWhiteSpace(row.Cell(101).GetString()) ? 0 : int.Parse(row.Cell(101).GetString());

                                    columnIndex = 108;
                                    godown.IncreaseTerm = row.Cell(108).GetString();

                                    columnIndex = 109;
                                    godown.IncreasePercentage = string.IsNullOrWhiteSpace(row.Cell(109).GetValue<string>()) ? 0 : float.Parse(row.Cell(109).GetValue<string>());

                                    columnIndex = 135;
                                    godown.NumberOfShutters = string.IsNullOrWhiteSpace(row.Cell(135).GetString()) ? 0 : int.Parse(row.Cell(135).GetString());

                                    columnIndex = 136;
                                    godown.ShutterRemark = row.Cell(136).GetString();

                                    columnIndex = 137;
                                    godown.WashroomForDriver = row.Cell(137).GetString();

                                    columnIndex = 138;
                                    godown.WashroomForFemale = row.Cell(138).GetString();

                                    columnIndex = 139;
                                    godown.WashroomForLabour = row.Cell(139).GetString();

                                    columnIndex = 140;
                                    godown.WashroomForOfficeMale = row.Cell(140).GetString();

                                    columnIndex = 141;
                                    godown.WashroomRemark = row.Cell(141).GetString();

                                    columnIndex = 142;
                                    godown.DrinkingWaterFacility = row.Cell(142).GetString();

                                    columnIndex = 143;
                                    godown.WaterFacilityRemark = row.Cell(143).GetString();

                                    columnIndex = 113;
                                    godown.IsTDSApplicable = row.Cell(113).GetString().ToLower() == "yes";

                                    columnIndex = 144;
                                    godown.NameOnBill = row.Cell(144).GetString();

                                    columnIndex = 116;
                                    godown.BillerId = string.IsNullOrWhiteSpace(row.Cell(116).GetString()) ? 0 : int.Parse(row.Cell(116).GetString()) ;

                                    columnIndex = 121;
                                    godown.FixCharges = string.IsNullOrWhiteSpace(row.Cell(121).GetValue<string>()) ? 0 : float.Parse(row.Cell(121).GetValue<string>());

                                    columnIndex = 120;
                                    godown.MeterNumber = row.Cell(120).GetString();

                                    columnIndex = 145;
                                    godown.ElectricityChargesType = row.Cell(145).GetString();

                                    columnIndex = 146;
                                    godown.ElectricityConnection = row.Cell(146).GetString();

                                    columnIndex = 147;
                                    godown.ElectricityPaymentType = row.Cell(147).GetString();

                                    columnIndex = 123;
                                    godown.BillPaymentDate = row.Cell(123).GetString();

                                    columnIndex = 124;
                                    godown.IsElectricityIncludedInRent = row.Cell(124).GetString().ToLower() == "yes";

                                    columnIndex = 26;
                                    godown.CreatedBy = row.Cell(26).GetString();

                                    columnIndex = 148;
                                    godown.EffectiveDate = row.Cell(148).GetString();

                                    columnIndex = 149;
                                    godown.PosessionDate = row.Cell(149).GetString();

                                    columnIndex = 150;
                                    godown.RentAgreementRemark = row.Cell(150).GetString();

                                    columnIndex = 151;
                                    godown.GodownInsurer = row.Cell(151).GetString();

                                    columnIndex = 152;
                                    godown.InsuranceNumber = "0";

                                    godownMap[key] = godown;

                                    godown.OwnerDetails = new List<GodownOwnerDetailsModel>();

                                }

                                else
                                {
                                    godown = godownMap[key];
                                }

                                string rentLinkLedgerStr = row.Cell(39).GetValue<string>();
                                int rentLinkLedger = string.IsNullOrWhiteSpace(rentLinkLedgerStr) ? 0 : int.Parse(rentLinkLedgerStr);

                                var owner = new GodownOwnerDetailsModel
                                {
                                    BranchName = row.Cell(1).GetString(),
                                    BranchId = string.IsNullOrWhiteSpace(row.Cell(4).GetString()) ? 0 : int.Parse(row.Cell(4).GetString()),
                                    GodownOwnerName = row.Cell(6).GetString(),
                                    CheckPaymentName = row.Cell(9).GetString(),
                                    MobileNo = 0,
                                    BankName = row.Cell(11).GetString(),
                                    BankAccountNumber = row.Cell(12).GetString(),
                                    BankIFSCCode = row.Cell(13).GetString(),
                                    PanNo = row.Cell(14).GetString(),
                                    AadharCardNo = row.Cell(15).GetString(),
                                    EmailId = row.Cell(16).GetString(),
                                    OwnerAddress = row.Cell(17).GetString(),
                                    StateId = string.IsNullOrWhiteSpace(row.Cell(18).GetString()) ? 0 : int.Parse(row.Cell(18).GetString()),
                                    DistrictId = string.IsNullOrWhiteSpace(row.Cell(20).GetString()) ? 0 : int.Parse(row.Cell(20).GetString()),
                                    CityId = string.IsNullOrWhiteSpace(row.Cell(22).GetString()) ? 0 : int.Parse(row.Cell(22).GetString()),
                                    RentPerPerson = float.Parse(row.Cell(8).GetValue<string>()),
                                    RentLinkLedger = rentLinkLedger,
                                    CreatedBy = row.Cell(26).GetString(),
                                    CIN = row.Cell(30).GetString(),
                                    MOA = row.Cell(31).GetString(),
                                    MSME = row.Cell(32).GetString(),
                                    DepositPerPerson = row.Cell(33).GetString(),
                                    DepositLinkLedger = row.Cell(40).GetString(),
                                    GSTDeclaration = row.Cell(34).GetString(),
                                    GSTNumber = row.Cell(35).GetString(),
                                    IsAadharPanLinked = row.Cell(36).GetString(),
                                    OwnershipType = row.Cell(37).GetString(),
                                    IsActive = true
                                };

                                if (godownMap[key].OwnerDetails == null)
                                    godownMap[key].OwnerDetails = new List<GodownOwnerDetailsModel>();

                                // godown.OwnerDetails.Add(owner);

                                godownMap[key].OwnerDetails.Add(owner);
                            }
                            catch (Exception ex)
                            {
                                return BadRequest($"Error: {ex.Message} at Excel row index {rowIndex}, column index {columnIndex}");
                            }

                            rowIndex++;
                        }



                    }
                    catch (Exception ex)
                    {
                        return BadRequest("Unexpected error: " + ex.Message);
                    }

                }
            }

            var godownList = godownMap.Values.ToList();

            foreach (var godown in godownList)
            {
                var result = await _mediator.Send(new AddGodownAndOwnerDataByExcelCommand()
                {
                    model = godown,
                });
            }
                return Ok(godownList);
        }

        private int? GetColumnIndex(Exception ex)
        {
            var stackTrace = ex.StackTrace?.Split('\n');
            if (stackTrace == null) return null;

            foreach (var line in stackTrace)
            {
                if (line.Contains("Cell("))
                {
                    // Try to extract column number from something like row.Cell(68)
                    var start = line.IndexOf("Cell(");
                    var end = line.IndexOf(")", start);
                    if (start != -1 && end != -1)
                    {
                        var col = line.Substring(start + 5, end - start - 5);
                        if (int.TryParse(col, out int colNum))
                            return colNum;
                    }
                }
            }
            return null;
        }

    }
}
