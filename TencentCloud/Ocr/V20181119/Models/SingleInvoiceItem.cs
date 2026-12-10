/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Ocr.V20181119.Models
{
    using System.Collections.Generic;

    public class SingleInvoiceItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 增值税专用发票
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VatSpecialInvoice")]
        public VatInvoiceInfo VatSpecialInvoice{ get; set; }

        /// <summary>
        /// 增值税普通发票
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VatCommonInvoice")]
        public VatInvoiceInfo VatCommonInvoice{ get; set; }

        /// <summary>
        /// 增值税电子普通发票
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VatElectronicCommonInvoice")]
        public VatInvoiceInfo VatElectronicCommonInvoice{ get; set; }

        /// <summary>
        /// 增值税电子专用发票
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VatElectronicSpecialInvoice")]
        public VatInvoiceInfo VatElectronicSpecialInvoice{ get; set; }

        /// <summary>
        /// 区块链电子发票
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VatElectronicInvoiceBlockchain")]
        public VatInvoiceInfo VatElectronicInvoiceBlockchain{ get; set; }

        /// <summary>
        /// 增值税电子普通发票(通行费)
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VatElectronicInvoiceToll")]
        public VatInvoiceInfo VatElectronicInvoiceToll{ get; set; }

        /// <summary>
        /// 电子发票(专用发票)
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VatElectronicSpecialInvoiceFull")]
        public VatElectronicInfo VatElectronicSpecialInvoiceFull{ get; set; }

        /// <summary>
        /// 电子发票(普通发票)
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VatElectronicInvoiceFull")]
        public VatElectronicInfo VatElectronicInvoiceFull{ get; set; }

        /// <summary>
        /// 通用机打发票
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachinePrintedInvoice")]
        public MachinePrintedInvoice MachinePrintedInvoice{ get; set; }

        /// <summary>
        /// 汽车票
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusInvoice")]
        public BusInvoice BusInvoice{ get; set; }

        /// <summary>
        /// 轮船票
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShippingInvoice")]
        public ShippingInvoice ShippingInvoice{ get; set; }

        /// <summary>
        /// 过路过桥费发票
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TollInvoice")]
        public TollInvoice TollInvoice{ get; set; }

        /// <summary>
        /// 其他发票
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OtherInvoice")]
        public OtherInvoice OtherInvoice{ get; set; }

        /// <summary>
        /// 机动车销售统一发票
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MotorVehicleSaleInvoice")]
        public MotorVehicleSaleInvoice MotorVehicleSaleInvoice{ get; set; }

        /// <summary>
        /// 二手车销售统一发票
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedCarPurchaseInvoice")]
        public UsedCarPurchaseInvoice UsedCarPurchaseInvoice{ get; set; }

        /// <summary>
        /// 增值税普通发票(卷票)
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VatInvoiceRoll")]
        public VatInvoiceRoll VatInvoiceRoll{ get; set; }

        /// <summary>
        /// 出租车发票
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaxiTicket")]
        public TaxiTicket TaxiTicket{ get; set; }

        /// <summary>
        /// 定额发票
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaInvoice")]
        public QuotaInvoice QuotaInvoice{ get; set; }

        /// <summary>
        /// 机票行程单
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AirTransport")]
        public AirTransport AirTransport{ get; set; }

        /// <summary>
        /// 非税收入通用票据
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NonTaxIncomeGeneralBill")]
        public NonTaxIncomeBill NonTaxIncomeGeneralBill{ get; set; }

        /// <summary>
        /// 非税收入一般缴款书(电子)
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NonTaxIncomeElectronicBill")]
        public NonTaxIncomeBill NonTaxIncomeElectronicBill{ get; set; }

        /// <summary>
        /// 火车票
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrainTicket")]
        public TrainTicket TrainTicket{ get; set; }

        /// <summary>
        /// 医疗门诊收费票据（电子）
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MedicalOutpatientInvoice")]
        public MedicalInvoice MedicalOutpatientInvoice{ get; set; }

        /// <summary>
        /// 医疗住院收费票据（电子）
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MedicalHospitalizedInvoice")]
        public MedicalInvoice MedicalHospitalizedInvoice{ get; set; }

        /// <summary>
        /// 增值税销货清单
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VatSalesList")]
        public VatInvoiceInfo VatSalesList{ get; set; }

        /// <summary>
        /// 电子发票（火车票）
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ElectronicTrainTicketFull")]
        public ElectronicTrainTicketFull ElectronicTrainTicketFull{ get; set; }

        /// <summary>
        /// 电子发票（机票行程单）
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ElectronicFlightTicketFull")]
        public ElectronicFlightTicketFull ElectronicFlightTicketFull{ get; set; }

        /// <summary>
        /// 完税凭证
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaxPayment")]
        public TaxPayment TaxPayment{ get; set; }

        /// <summary>
        /// 海关缴款
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomsPaymentReceipt")]
        public CustomsPaymentReceipt CustomsPaymentReceipt{ get; set; }

        /// <summary>
        /// 银行回单
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BankSlip")]
        public BankSlip BankSlip{ get; set; }

        /// <summary>
        /// 网约车行程单
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OnlineTaxiItinerary")]
        public OnlineTaxiItinerary OnlineTaxiItinerary{ get; set; }

        /// <summary>
        /// 海关进/出口货物报关单
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomsDeclaration")]
        public CustomsDeclaration CustomsDeclaration{ get; set; }

        /// <summary>
        /// 海外发票
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OverseasInvoice")]
        public OverseasInvoice OverseasInvoice{ get; set; }

        /// <summary>
        /// 购物小票
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShoppingReceipt")]
        public ShoppingReceipt ShoppingReceipt{ get; set; }

        /// <summary>
        /// 销货清单
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SaleInventory")]
        public SaleInventory SaleInventory{ get; set; }

        /// <summary>
        /// 机动车销售统一发票（电子）
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MotorVehicleSaleInvoiceElectronic")]
        public MotorVehicleSaleInvoice MotorVehicleSaleInvoiceElectronic{ get; set; }

        /// <summary>
        /// 二手车销售统一发票（电子）
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedCarPurchaseInvoiceElectronic")]
        public UsedCarPurchaseInvoice UsedCarPurchaseInvoiceElectronic{ get; set; }

        /// <summary>
        /// 通行费电子票据汇总单
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ElectronicTollSummary")]
        public ElectronicTollSummary ElectronicTollSummary{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "VatSpecialInvoice.", this.VatSpecialInvoice);
            this.SetParamObj(map, prefix + "VatCommonInvoice.", this.VatCommonInvoice);
            this.SetParamObj(map, prefix + "VatElectronicCommonInvoice.", this.VatElectronicCommonInvoice);
            this.SetParamObj(map, prefix + "VatElectronicSpecialInvoice.", this.VatElectronicSpecialInvoice);
            this.SetParamObj(map, prefix + "VatElectronicInvoiceBlockchain.", this.VatElectronicInvoiceBlockchain);
            this.SetParamObj(map, prefix + "VatElectronicInvoiceToll.", this.VatElectronicInvoiceToll);
            this.SetParamObj(map, prefix + "VatElectronicSpecialInvoiceFull.", this.VatElectronicSpecialInvoiceFull);
            this.SetParamObj(map, prefix + "VatElectronicInvoiceFull.", this.VatElectronicInvoiceFull);
            this.SetParamObj(map, prefix + "MachinePrintedInvoice.", this.MachinePrintedInvoice);
            this.SetParamObj(map, prefix + "BusInvoice.", this.BusInvoice);
            this.SetParamObj(map, prefix + "ShippingInvoice.", this.ShippingInvoice);
            this.SetParamObj(map, prefix + "TollInvoice.", this.TollInvoice);
            this.SetParamObj(map, prefix + "OtherInvoice.", this.OtherInvoice);
            this.SetParamObj(map, prefix + "MotorVehicleSaleInvoice.", this.MotorVehicleSaleInvoice);
            this.SetParamObj(map, prefix + "UsedCarPurchaseInvoice.", this.UsedCarPurchaseInvoice);
            this.SetParamObj(map, prefix + "VatInvoiceRoll.", this.VatInvoiceRoll);
            this.SetParamObj(map, prefix + "TaxiTicket.", this.TaxiTicket);
            this.SetParamObj(map, prefix + "QuotaInvoice.", this.QuotaInvoice);
            this.SetParamObj(map, prefix + "AirTransport.", this.AirTransport);
            this.SetParamObj(map, prefix + "NonTaxIncomeGeneralBill.", this.NonTaxIncomeGeneralBill);
            this.SetParamObj(map, prefix + "NonTaxIncomeElectronicBill.", this.NonTaxIncomeElectronicBill);
            this.SetParamObj(map, prefix + "TrainTicket.", this.TrainTicket);
            this.SetParamObj(map, prefix + "MedicalOutpatientInvoice.", this.MedicalOutpatientInvoice);
            this.SetParamObj(map, prefix + "MedicalHospitalizedInvoice.", this.MedicalHospitalizedInvoice);
            this.SetParamObj(map, prefix + "VatSalesList.", this.VatSalesList);
            this.SetParamObj(map, prefix + "ElectronicTrainTicketFull.", this.ElectronicTrainTicketFull);
            this.SetParamObj(map, prefix + "ElectronicFlightTicketFull.", this.ElectronicFlightTicketFull);
            this.SetParamObj(map, prefix + "TaxPayment.", this.TaxPayment);
            this.SetParamObj(map, prefix + "CustomsPaymentReceipt.", this.CustomsPaymentReceipt);
            this.SetParamObj(map, prefix + "BankSlip.", this.BankSlip);
            this.SetParamObj(map, prefix + "OnlineTaxiItinerary.", this.OnlineTaxiItinerary);
            this.SetParamObj(map, prefix + "CustomsDeclaration.", this.CustomsDeclaration);
            this.SetParamObj(map, prefix + "OverseasInvoice.", this.OverseasInvoice);
            this.SetParamObj(map, prefix + "ShoppingReceipt.", this.ShoppingReceipt);
            this.SetParamObj(map, prefix + "SaleInventory.", this.SaleInventory);
            this.SetParamObj(map, prefix + "MotorVehicleSaleInvoiceElectronic.", this.MotorVehicleSaleInvoiceElectronic);
            this.SetParamObj(map, prefix + "UsedCarPurchaseInvoiceElectronic.", this.UsedCarPurchaseInvoiceElectronic);
            this.SetParamObj(map, prefix + "ElectronicTollSummary.", this.ElectronicTollSummary);
        }
    }
}

