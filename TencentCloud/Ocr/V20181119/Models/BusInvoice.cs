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

    public class BusInvoice : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 发票名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Title")]
        public string Title{ get; set; }

        /// <summary>
        /// 是否存在二维码（1：有，0：无）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QRCodeMark")]
        public long? QRCodeMark{ get; set; }

        /// <summary>
        /// 发票号码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Number")]
        public string Number{ get; set; }

        /// <summary>
        /// 发票代码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Code")]
        public string Code{ get; set; }

        /// <summary>
        /// 开票日期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Date")]
        public string Date{ get; set; }

        /// <summary>
        /// 乘车时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeGetOn")]
        public string TimeGetOn{ get; set; }

        /// <summary>
        /// 乘车日期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DateGetOn")]
        public string DateGetOn{ get; set; }

        /// <summary>
        /// 出发车站
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StationGetOn")]
        public string StationGetOn{ get; set; }

        /// <summary>
        /// 到达车站
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StationGetOff")]
        public string StationGetOff{ get; set; }

        /// <summary>
        /// 票价
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Total")]
        public string Total{ get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserName")]
        public string UserName{ get; set; }

        /// <summary>
        /// 消费类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Kind")]
        public string Kind{ get; set; }

        /// <summary>
        /// 身份证号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserID")]
        public string UserID{ get; set; }

        /// <summary>
        /// 省
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Province")]
        public string Province{ get; set; }

        /// <summary>
        /// 市
        /// </summary>
        [Newtonsoft.Json.JsonProperty("City")]
        public string City{ get; set; }

        /// <summary>
        /// 乘车地点
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlaceGetOn")]
        public string PlaceGetOn{ get; set; }

        /// <summary>
        /// 检票口
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GateNumber")]
        public string GateNumber{ get; set; }

        /// <summary>
        /// 客票类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TicketType")]
        public string TicketType{ get; set; }

        /// <summary>
        /// 车型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VehicleType")]
        public string VehicleType{ get; set; }

        /// <summary>
        /// 座位号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SeatNumber")]
        public string SeatNumber{ get; set; }

        /// <summary>
        /// 车次
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrainNumber")]
        public string TrainNumber{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Title", this.Title);
            this.SetParamSimple(map, prefix + "QRCodeMark", this.QRCodeMark);
            this.SetParamSimple(map, prefix + "Number", this.Number);
            this.SetParamSimple(map, prefix + "Code", this.Code);
            this.SetParamSimple(map, prefix + "Date", this.Date);
            this.SetParamSimple(map, prefix + "TimeGetOn", this.TimeGetOn);
            this.SetParamSimple(map, prefix + "DateGetOn", this.DateGetOn);
            this.SetParamSimple(map, prefix + "StationGetOn", this.StationGetOn);
            this.SetParamSimple(map, prefix + "StationGetOff", this.StationGetOff);
            this.SetParamSimple(map, prefix + "Total", this.Total);
            this.SetParamSimple(map, prefix + "UserName", this.UserName);
            this.SetParamSimple(map, prefix + "Kind", this.Kind);
            this.SetParamSimple(map, prefix + "UserID", this.UserID);
            this.SetParamSimple(map, prefix + "Province", this.Province);
            this.SetParamSimple(map, prefix + "City", this.City);
            this.SetParamSimple(map, prefix + "PlaceGetOn", this.PlaceGetOn);
            this.SetParamSimple(map, prefix + "GateNumber", this.GateNumber);
            this.SetParamSimple(map, prefix + "TicketType", this.TicketType);
            this.SetParamSimple(map, prefix + "VehicleType", this.VehicleType);
            this.SetParamSimple(map, prefix + "SeatNumber", this.SeatNumber);
            this.SetParamSimple(map, prefix + "TrainNumber", this.TrainNumber);
        }
    }
}

