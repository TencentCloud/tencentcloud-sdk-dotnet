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

namespace TencentCloud.Vpc.V20170312.Models
{
    using System.Collections.Generic;

    public class CustomerGateway : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>用户网关唯一ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomerGatewayId")]
        public string CustomerGatewayId{ get; set; }

        /// <summary>
        /// <p>网关名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomerGatewayName")]
        public string CustomerGatewayName{ get; set; }

        /// <summary>
        /// <p>公网地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpAddress")]
        public string IpAddress{ get; set; }

        /// <summary>
        /// <p>创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// <p>BGP ASN。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BgpAsn")]
        public ulong? BgpAsn{ get; set; }

        /// <summary>
        /// <p>关联通道数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpnConnNum")]
        public ulong? VpnConnNum{ get; set; }

        /// <summary>
        /// <p>标签信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagSet")]
        public Tag[] TagSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CustomerGatewayId", this.CustomerGatewayId);
            this.SetParamSimple(map, prefix + "CustomerGatewayName", this.CustomerGatewayName);
            this.SetParamSimple(map, prefix + "IpAddress", this.IpAddress);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "BgpAsn", this.BgpAsn);
            this.SetParamSimple(map, prefix + "VpnConnNum", this.VpnConnNum);
            this.SetParamArrayObj(map, prefix + "TagSet.", this.TagSet);
        }
    }
}

