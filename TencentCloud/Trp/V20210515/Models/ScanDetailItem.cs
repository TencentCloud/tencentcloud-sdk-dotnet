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

namespace TencentCloud.Trp.V20210515.Models
{
    using System.Collections.Generic;

    public class ScanDetailItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>用户ID，也可以为手机号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uid")]
        public string Uid{ get; set; }

        /// <summary>
        /// <p>时间</p><p>参数格式：YYYYMMDDHHMMSS</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Time")]
        public string Time{ get; set; }

        /// <summary>
        /// <p>省</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProvinceName")]
        public string ProvinceName{ get; set; }

        /// <summary>
        /// <p>市</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CityName")]
        public string CityName{ get; set; }

        /// <summary>
        /// <p>区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionName")]
        public string RegionName{ get; set; }

        /// <summary>
        /// <p>品牌</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BrandName")]
        public string BrandName{ get; set; }

        /// <summary>
        /// <p>品规</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecName")]
        public string SpecName{ get; set; }

        /// <summary>
        /// <p>IP，可选，需符合IP格式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IP")]
        public string IP{ get; set; }

        /// <summary>
        /// <p>码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Code")]
        public string Code{ get; set; }

        /// <summary>
        /// <p>Uid扩展字段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtUid")]
        public string ExtUid{ get; set; }

        /// <summary>
        /// <p>维度</p><p>取值范围：[-90, 90]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Latitude")]
        public float? Latitude{ get; set; }

        /// <summary>
        /// <p>精度</p><p>取值范围：[-180, 180]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Longitude")]
        public float? Longitude{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Uid", this.Uid);
            this.SetParamSimple(map, prefix + "Time", this.Time);
            this.SetParamSimple(map, prefix + "ProvinceName", this.ProvinceName);
            this.SetParamSimple(map, prefix + "CityName", this.CityName);
            this.SetParamSimple(map, prefix + "RegionName", this.RegionName);
            this.SetParamSimple(map, prefix + "BrandName", this.BrandName);
            this.SetParamSimple(map, prefix + "SpecName", this.SpecName);
            this.SetParamSimple(map, prefix + "IP", this.IP);
            this.SetParamSimple(map, prefix + "Code", this.Code);
            this.SetParamSimple(map, prefix + "ExtUid", this.ExtUid);
            this.SetParamSimple(map, prefix + "Latitude", this.Latitude);
            this.SetParamSimple(map, prefix + "Longitude", this.Longitude);
        }
    }
}

