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

namespace TencentCloud.Antiddos.V20200309.Models
{
    using System.Collections.Generic;

    public class DescribeBasicDeviceStatusRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>IP 资源列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpList")]
        public string[] IpList{ get; set; }

        /// <summary>
        /// <p>域名化资源传id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdList")]
        public string[] IdList{ get; set; }

        /// <summary>
        /// <p>地域名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterRegion")]
        public ulong? FilterRegion{ get; set; }

        /// <summary>
        /// <p>cnameWaf资源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CnameWafIdList")]
        public string[] CnameWafIdList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "IpList.", this.IpList);
            this.SetParamArraySimple(map, prefix + "IdList.", this.IdList);
            this.SetParamSimple(map, prefix + "FilterRegion", this.FilterRegion);
            this.SetParamArraySimple(map, prefix + "CnameWafIdList.", this.CnameWafIdList);
        }
    }
}

