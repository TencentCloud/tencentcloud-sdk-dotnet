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

    public class DescribeGroupDomainConfigResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 域名解析就近接入配置列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessRegionList")]
        public DomainAccessRegionDict[] AccessRegionList{ get; set; }

        /// <summary>
        /// 默认访问Ip。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultDnsIp")]
        public string DefaultDnsIp{ get; set; }

        /// <summary>
        /// 通道组ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public string GroupId{ get; set; }

        /// <summary>
        /// 接入地域的配置的总数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessRegionCount")]
        public long? AccessRegionCount{ get; set; }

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
            this.SetParamArrayObj(map, prefix + "AccessRegionList.", this.AccessRegionList);
            this.SetParamSimple(map, prefix + "DefaultDnsIp", this.DefaultDnsIp);
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "AccessRegionCount", this.AccessRegionCount);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

