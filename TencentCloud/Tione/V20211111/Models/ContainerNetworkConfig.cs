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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class ContainerNetworkConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>是否开启独立容器网络</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// <p>容器网段，IPv4 私有地址段标准 CIDR；开启时必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerCidr")]
        public string ContainerCidr{ get; set; }

        /// <summary>
        /// <p>RDMA 网段，IPv4 私有地址段标准 CIDR</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RdmaCidr")]
        public string RdmaCidr{ get; set; }

        /// <summary>
        /// <p>RDMA 网卡（RDMA 设备名，如 mlx5_0）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RdmaDeviceList")]
        public string[] RdmaDeviceList{ get; set; }

        /// <summary>
        /// <p>新字段：容器网段配置列表，最多 10 条；非空时以此为准，ContainerCidr 仅为兼容旧调用方保留</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerCidrConfigList")]
        public ContainerCidrConfig[] ContainerCidrConfigList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamSimple(map, prefix + "ContainerCidr", this.ContainerCidr);
            this.SetParamSimple(map, prefix + "RdmaCidr", this.RdmaCidr);
            this.SetParamArraySimple(map, prefix + "RdmaDeviceList.", this.RdmaDeviceList);
            this.SetParamArrayObj(map, prefix + "ContainerCidrConfigList.", this.ContainerCidrConfigList);
        }
    }
}

