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

    public class ModifyNetworkInterfaceAttributeRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>弹性网卡实例ID，例如：eni-pxir56ns。可通过<a href="https://cloud.tencent.com/document/product/215/15817">DescribeNetworkInterfaces</a>接口获取。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkInterfaceId")]
        public string NetworkInterfaceId{ get; set; }

        /// <summary>
        /// <p>弹性网卡名称，最大长度不能超过60个字节。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkInterfaceName")]
        public string NetworkInterfaceName{ get; set; }

        /// <summary>
        /// <p>弹性网卡描述，可任意命名，但不得超过60个字符。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkInterfaceDescription")]
        public string NetworkInterfaceDescription{ get; set; }

        /// <summary>
        /// <p>指定绑定的安全组，例如:[&#39;sg-1dd51d&#39;]。可通过<a href="https://cloud.tencent.com/document/product/215/15808">DescribeSecurityGroups</a>接口获取。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupIds")]
        public string[] SecurityGroupIds{ get; set; }

        /// <summary>
        /// <p>网卡trunking模式设置，Enable-开启，Disable--关闭，默认关闭。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrunkingFlag")]
        public string TrunkingFlag{ get; set; }

        /// <summary>
        /// <p>连接跟踪超时时间配置，单位：秒。</p><p>只修改结构体内填写的字段，未填写的字段保持原值不变。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionTrackingSpecification")]
        public ConnectionTrackingSpecification ConnectionTrackingSpecification{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "NetworkInterfaceId", this.NetworkInterfaceId);
            this.SetParamSimple(map, prefix + "NetworkInterfaceName", this.NetworkInterfaceName);
            this.SetParamSimple(map, prefix + "NetworkInterfaceDescription", this.NetworkInterfaceDescription);
            this.SetParamArraySimple(map, prefix + "SecurityGroupIds.", this.SecurityGroupIds);
            this.SetParamSimple(map, prefix + "TrunkingFlag", this.TrunkingFlag);
            this.SetParamObj(map, prefix + "ConnectionTrackingSpecification.", this.ConnectionTrackingSpecification);
        }
    }
}

