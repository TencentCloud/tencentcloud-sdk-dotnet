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

    public class ElectronicAirTransportDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>航段序号</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlightSegment")]
        public string FlightSegment{ get; set; }

        /// <summary>
        /// <p>始发站</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StationGetOn")]
        public string StationGetOn{ get; set; }

        /// <summary>
        /// <p>目的站</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StationGetOff")]
        public string StationGetOff{ get; set; }

        /// <summary>
        /// <p>承运人</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Carrier")]
        public string Carrier{ get; set; }

        /// <summary>
        /// <p>航班号</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlightNumber")]
        public string FlightNumber{ get; set; }

        /// <summary>
        /// <p>座位等级</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SeatLevel")]
        public string SeatLevel{ get; set; }

        /// <summary>
        /// <p>承运日期</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlightDate")]
        public string FlightDate{ get; set; }

        /// <summary>
        /// <p>起飞时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DepartureTime")]
        public string DepartureTime{ get; set; }

        /// <summary>
        /// <p>客票级别/客票类别</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FareBasis")]
        public string FareBasis{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FlightSegment", this.FlightSegment);
            this.SetParamSimple(map, prefix + "StationGetOn", this.StationGetOn);
            this.SetParamSimple(map, prefix + "StationGetOff", this.StationGetOff);
            this.SetParamSimple(map, prefix + "Carrier", this.Carrier);
            this.SetParamSimple(map, prefix + "FlightNumber", this.FlightNumber);
            this.SetParamSimple(map, prefix + "SeatLevel", this.SeatLevel);
            this.SetParamSimple(map, prefix + "FlightDate", this.FlightDate);
            this.SetParamSimple(map, prefix + "DepartureTime", this.DepartureTime);
            this.SetParamSimple(map, prefix + "FareBasis", this.FareBasis);
        }
    }
}

