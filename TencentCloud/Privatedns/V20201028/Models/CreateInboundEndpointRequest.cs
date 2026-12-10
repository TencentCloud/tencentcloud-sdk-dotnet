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

namespace TencentCloud.Privatedns.V20201028.Models
{
    using System.Collections.Generic;

    public class CreateInboundEndpointRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndpointName")]
        public string EndpointName{ get; set; }

        /// <summary>
        /// 地域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndpointRegion")]
        public string EndpointRegion{ get; set; }

        /// <summary>
        /// vpcid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndpointVpc")]
        public string EndpointVpc{ get; set; }

        /// <summary>
        /// 子网信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetIp")]
        public SubnetIpInfo[] SubnetIp{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EndpointName", this.EndpointName);
            this.SetParamSimple(map, prefix + "EndpointRegion", this.EndpointRegion);
            this.SetParamSimple(map, prefix + "EndpointVpc", this.EndpointVpc);
            this.SetParamArrayObj(map, prefix + "SubnetIp.", this.SubnetIp);
        }
    }
}

