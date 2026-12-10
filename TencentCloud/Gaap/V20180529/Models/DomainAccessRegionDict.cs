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

namespace TencentCloud.Gaap.V20180529.Models
{
    using System.Collections.Generic;

    public class DomainAccessRegionDict : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 就近接入区域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NationCountryInnerList")]
        public NationCountryInnerInfo[] NationCountryInnerList{ get; set; }

        /// <summary>
        /// 加速区域通道列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyList")]
        public ProxyIdDict[] ProxyList{ get; set; }

        /// <summary>
        /// 加速区域ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionId")]
        public string RegionId{ get; set; }

        /// <summary>
        /// 加速区域内部编码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GeographicalZoneInnerCode")]
        public string GeographicalZoneInnerCode{ get; set; }

        /// <summary>
        /// 加速区域所属大洲内部编码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContinentInnerCode")]
        public string ContinentInnerCode{ get; set; }

        /// <summary>
        /// 加速区域别名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionName")]
        public string RegionName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "NationCountryInnerList.", this.NationCountryInnerList);
            this.SetParamArrayObj(map, prefix + "ProxyList.", this.ProxyList);
            this.SetParamSimple(map, prefix + "RegionId", this.RegionId);
            this.SetParamSimple(map, prefix + "GeographicalZoneInnerCode", this.GeographicalZoneInnerCode);
            this.SetParamSimple(map, prefix + "ContinentInnerCode", this.ContinentInnerCode);
            this.SetParamSimple(map, prefix + "RegionName", this.RegionName);
        }
    }
}

