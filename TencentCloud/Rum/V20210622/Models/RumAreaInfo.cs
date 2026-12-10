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

namespace TencentCloud.Rum.V20210622.Models
{
    using System.Collections.Generic;

    public class RumAreaInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 片区Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AreaId")]
        public long? AreaId{ get; set; }

        /// <summary>
        /// 片区状态(1=有效，2=无效)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AreaStatus")]
        public long? AreaStatus{ get; set; }

        /// <summary>
        /// 片区名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AreaName")]
        public string AreaName{ get; set; }

        /// <summary>
        /// 片区Key
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AreaKey")]
        public string AreaKey{ get; set; }

        /// <summary>
        /// 地域码表 id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AreaRegionID")]
        public string AreaRegionID{ get; set; }

        /// <summary>
        /// 地域码表 code 如 ap-xxx（xxx 为地域词）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AreaRegionCode")]
        public string AreaRegionCode{ get; set; }

        /// <summary>
        /// 地域缩写
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AreaAbbr")]
        public string AreaAbbr{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AreaId", this.AreaId);
            this.SetParamSimple(map, prefix + "AreaStatus", this.AreaStatus);
            this.SetParamSimple(map, prefix + "AreaName", this.AreaName);
            this.SetParamSimple(map, prefix + "AreaKey", this.AreaKey);
            this.SetParamSimple(map, prefix + "AreaRegionID", this.AreaRegionID);
            this.SetParamSimple(map, prefix + "AreaRegionCode", this.AreaRegionCode);
            this.SetParamSimple(map, prefix + "AreaAbbr", this.AreaAbbr);
        }
    }
}

