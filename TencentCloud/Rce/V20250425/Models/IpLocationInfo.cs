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

namespace TencentCloud.Rce.V20250425.Models
{
    using System.Collections.Generic;

    public class IpLocationInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>IP地址所属国家</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Country")]
        public string Country{ get; set; }

        /// <summary>
        /// <p>IP地址所属省份</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// <p>IP地址所属城市</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("City")]
        public string City{ get; set; }

        /// <summary>
        /// <p>IP地址所属地区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("District")]
        public string District{ get; set; }

        /// <summary>
        /// <p>IP地址的经度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Longitude")]
        public string Longitude{ get; set; }

        /// <summary>
        /// <p>IP地址的纬度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Latitude")]
        public string Latitude{ get; set; }

        /// <summary>
        /// <p>IP地址所属时区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timezone")]
        public string Timezone{ get; set; }

        /// <summary>
        /// <p>IP地址的邮政编码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZipCode")]
        public string ZipCode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Country", this.Country);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "City", this.City);
            this.SetParamSimple(map, prefix + "District", this.District);
            this.SetParamSimple(map, prefix + "Longitude", this.Longitude);
            this.SetParamSimple(map, prefix + "Latitude", this.Latitude);
            this.SetParamSimple(map, prefix + "Timezone", this.Timezone);
            this.SetParamSimple(map, prefix + "ZipCode", this.ZipCode);
        }
    }
}

