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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class DescribeRaspAutoOpenConfigResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>主机资产自动开启 0:关闭 1:开启</p><p>枚举值：</p><ul><li>0： 关闭</li><li>1： 开启</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostSwitch")]
        public ulong? HostSwitch{ get; set; }

        /// <summary>
        /// <p>容器资产(容器主机节点+超级节点)自动开启 0:关闭 1:开启</p><p>枚举值：</p><ul><li>0： 关闭</li><li>1： 开启</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerSwitch")]
        public ulong? ContainerSwitch{ get; set; }

        /// <summary>
        /// <p>防护配置，未配置时为默认配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Config")]
        public RaspAutoOpenProtectionConfig Config{ get; set; }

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
            this.SetParamSimple(map, prefix + "HostSwitch", this.HostSwitch);
            this.SetParamSimple(map, prefix + "ContainerSwitch", this.ContainerSwitch);
            this.SetParamObj(map, prefix + "Config.", this.Config);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

