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

namespace TencentCloud.Domain.V20180808.Models
{
    using System.Collections.Generic;

    public class ReservedPreDomainsResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 预定成功域名列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SucDomainList")]
        public string[] SucDomainList{ get; set; }

        /// <summary>
        /// 预定失败域名列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailDomainList")]
        public FailReservedDomainInfo[] FailDomainList{ get; set; }

        /// <summary>
        /// 域名预定成功详情
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SucDomains")]
        public SucDomainInfo[] SucDomains{ get; set; }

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
            this.SetParamArraySimple(map, prefix + "SucDomainList.", this.SucDomainList);
            this.SetParamArrayObj(map, prefix + "FailDomainList.", this.FailDomainList);
            this.SetParamArrayObj(map, prefix + "SucDomains.", this.SucDomains);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

