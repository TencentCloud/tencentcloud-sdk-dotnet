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

namespace TencentCloud.Waf.V20180125.Models
{
    using System.Collections.Generic;

    public class DescribeDomainCountInfoResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 域名总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllDomain")]
        public ulong? AllDomain{ get; set; }

        /// <summary>
        /// 最近发现时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// 接入域名总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WafDomainCount")]
        public ulong? WafDomainCount{ get; set; }

        /// <summary>
        /// 剩下配额
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LeftDomainCount")]
        public ulong? LeftDomainCount{ get; set; }

        /// <summary>
        /// 开启防护域名数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenWafDomain")]
        public ulong? OpenWafDomain{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AllDomain", this.AllDomain);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "WafDomainCount", this.WafDomainCount);
            this.SetParamSimple(map, prefix + "LeftDomainCount", this.LeftDomainCount);
            this.SetParamSimple(map, prefix + "OpenWafDomain", this.OpenWafDomain);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

