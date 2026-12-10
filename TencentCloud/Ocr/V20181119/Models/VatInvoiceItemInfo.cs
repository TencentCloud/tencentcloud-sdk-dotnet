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

    public class VatInvoiceItemInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 项目名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 规格型号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Specification")]
        public string Specification{ get; set; }

        /// <summary>
        /// 单位
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Unit")]
        public string Unit{ get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Quantity")]
        public string Quantity{ get; set; }

        /// <summary>
        /// 单价
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Price")]
        public string Price{ get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Total")]
        public string Total{ get; set; }

        /// <summary>
        /// 税率
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaxRate")]
        public string TaxRate{ get; set; }

        /// <summary>
        /// 税额
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tax")]
        public string Tax{ get; set; }

        /// <summary>
        /// 通行日期起
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DateStart")]
        public string DateStart{ get; set; }

        /// <summary>
        /// 通行日期止
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DateEnd")]
        public string DateEnd{ get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicensePlate")]
        public string LicensePlate{ get; set; }

        /// <summary>
        /// 车辆类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VehicleType")]
        public string VehicleType{ get; set; }

        /// <summary>
        /// 序号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SerialNumber")]
        public string SerialNumber{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Specification", this.Specification);
            this.SetParamSimple(map, prefix + "Unit", this.Unit);
            this.SetParamSimple(map, prefix + "Quantity", this.Quantity);
            this.SetParamSimple(map, prefix + "Price", this.Price);
            this.SetParamSimple(map, prefix + "Total", this.Total);
            this.SetParamSimple(map, prefix + "TaxRate", this.TaxRate);
            this.SetParamSimple(map, prefix + "Tax", this.Tax);
            this.SetParamSimple(map, prefix + "DateStart", this.DateStart);
            this.SetParamSimple(map, prefix + "DateEnd", this.DateEnd);
            this.SetParamSimple(map, prefix + "LicensePlate", this.LicensePlate);
            this.SetParamSimple(map, prefix + "VehicleType", this.VehicleType);
            this.SetParamSimple(map, prefix + "SerialNumber", this.SerialNumber);
        }
    }
}

