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

namespace TencentCloud.Essbasic.V20201222.Models
{
    using System.Collections.Generic;

    public class Address : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 省份
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Province")]
        public string Province{ get; set; }

        /// <summary>
        /// 城市
        /// </summary>
        [Newtonsoft.Json.JsonProperty("City")]
        public string City{ get; set; }

        /// <summary>
        /// 区县
        /// </summary>
        [Newtonsoft.Json.JsonProperty("County")]
        public string County{ get; set; }

        /// <summary>
        /// 详细地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Details")]
        public string Details{ get; set; }

        /// <summary>
        /// 国家，默认中国
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Country")]
        public string Country{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Province", this.Province);
            this.SetParamSimple(map, prefix + "City", this.City);
            this.SetParamSimple(map, prefix + "County", this.County);
            this.SetParamSimple(map, prefix + "Details", this.Details);
            this.SetParamSimple(map, prefix + "Country", this.Country);
        }
    }
}

