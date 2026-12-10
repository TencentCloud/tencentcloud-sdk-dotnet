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

    public class ElectronicAirTransport : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>发票代码</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Code")]
        public string Code{ get; set; }

        /// <summary>
        /// <p>发票号码</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Number")]
        public string Number{ get; set; }

        /// <summary>
        /// <p>开票日期</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Date")]
        public string Date{ get; set; }

        /// <summary>
        /// <p>金额</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Amount")]
        public string Amount{ get; set; }

        /// <summary>
        /// <p>校验码</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckCode")]
        public string CheckCode{ get; set; }

        /// <summary>
        /// <p>价税合计</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Total")]
        public string Total{ get; set; }

        /// <summary>
        /// <p>抵扣标志</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeductionMark")]
        public string DeductionMark{ get; set; }

        /// <summary>
        /// <p>发票状态代码，0正常 1 未更新  2作废 3已红冲</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StateCode")]
        public string StateCode{ get; set; }

        /// <summary>
        /// <p>购方识别号</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BuyerTaxCode")]
        public string BuyerTaxCode{ get; set; }

        /// <summary>
        /// <p>购方名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BuyerName")]
        public string BuyerName{ get; set; }

        /// <summary>
        /// <p>合计税额</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tax")]
        public string Tax{ get; set; }

        /// <summary>
        /// <p>国内国际标识</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomesticInternationalMark")]
        public string DomesticInternationalMark{ get; set; }

        /// <summary>
        /// <p>旅客姓名</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PassengerName")]
        public string PassengerName{ get; set; }

        /// <summary>
        /// <p>有效身份证件号码</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PassengerNo")]
        public string PassengerNo{ get; set; }

        /// <summary>
        /// <p>电子客票号码</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ElectronicNumber")]
        public string ElectronicNumber{ get; set; }

        /// <summary>
        /// <p>全电发票（航空运输电子客票行程单）详细信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ElectronicAirTransportDetails")]
        public ElectronicAirTransportDetail[] ElectronicAirTransportDetails{ get; set; }

        /// <summary>
        /// <p>票价</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Fare")]
        public string Fare{ get; set; }

        /// <summary>
        /// <p>燃油附加费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FuelSurcharge")]
        public string FuelSurcharge{ get; set; }

        /// <summary>
        /// <p>增值税税额</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaxAmount")]
        public string TaxAmount{ get; set; }

        /// <summary>
        /// <p>民航发展基金</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DevelopmentFund")]
        public string DevelopmentFund{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Code", this.Code);
            this.SetParamSimple(map, prefix + "Number", this.Number);
            this.SetParamSimple(map, prefix + "Date", this.Date);
            this.SetParamSimple(map, prefix + "Amount", this.Amount);
            this.SetParamSimple(map, prefix + "CheckCode", this.CheckCode);
            this.SetParamSimple(map, prefix + "Total", this.Total);
            this.SetParamSimple(map, prefix + "DeductionMark", this.DeductionMark);
            this.SetParamSimple(map, prefix + "StateCode", this.StateCode);
            this.SetParamSimple(map, prefix + "BuyerTaxCode", this.BuyerTaxCode);
            this.SetParamSimple(map, prefix + "BuyerName", this.BuyerName);
            this.SetParamSimple(map, prefix + "Tax", this.Tax);
            this.SetParamSimple(map, prefix + "DomesticInternationalMark", this.DomesticInternationalMark);
            this.SetParamSimple(map, prefix + "PassengerName", this.PassengerName);
            this.SetParamSimple(map, prefix + "PassengerNo", this.PassengerNo);
            this.SetParamSimple(map, prefix + "ElectronicNumber", this.ElectronicNumber);
            this.SetParamArrayObj(map, prefix + "ElectronicAirTransportDetails.", this.ElectronicAirTransportDetails);
            this.SetParamSimple(map, prefix + "Fare", this.Fare);
            this.SetParamSimple(map, prefix + "FuelSurcharge", this.FuelSurcharge);
            this.SetParamSimple(map, prefix + "TaxAmount", this.TaxAmount);
            this.SetParamSimple(map, prefix + "DevelopmentFund", this.DevelopmentFund);
        }
    }
}

