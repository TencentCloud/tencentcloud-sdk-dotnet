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

namespace TencentCloud.Tke.V20180525.Models
{
    using System.Collections.Generic;

    public class DescribeExternalNodeSupportConfigResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 用于分配集群容器和服务 IP 的 CIDR，不得与 VPC CIDR 冲突，也不得与同 VPC 内其他集群 CIDR 冲突。且网段范围必须在内网网段内，例如:10.1.0.0/14, 192.168.0.1/18,172.16.0.0/16。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterCIDR")]
        public string ClusterCIDR{ get; set; }

        /// <summary>
        /// 集群网络插件类型，支持：CiliumOverlay、HostNetwork
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkType")]
        public string NetworkType{ get; set; }

        /// <summary>
        /// 子网ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// 是否开启注册节点专线连接支持
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// 节点所属交换机的BGP AS 号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AS")]
        public string AS{ get; set; }

        /// <summary>
        /// 节点所属交换机的交换机 IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SwitchIP")]
        public string SwitchIP{ get; set; }

        /// <summary>
        /// 开启注册节点池状态，支持 Initializing、InitFailed、Enabled、Disabled
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 如果开启失败原因
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedReason")]
        public string FailedReason{ get; set; }

        /// <summary>
        /// 内网访问地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Master")]
        public string Master{ get; set; }

        /// <summary>
        /// 镜像仓库代理地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Proxy")]
        public string Proxy{ get; set; }

        /// <summary>
        /// 开启注册节点能力的进度
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Progress")]
        public Step[] Progress{ get; set; }

        /// <summary>
        /// 是否开启注册节点公网连接支持
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnabledPublicConnect")]
        public bool? EnabledPublicConnect{ get; set; }

        /// <summary>
        /// 注册节点公网版公网连接地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicConnectUrl")]
        public string PublicConnectUrl{ get; set; }

        /// <summary>
        /// 注册节点公网版自定义域名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicCustomDomain")]
        public string PublicCustomDomain{ get; set; }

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
            this.SetParamSimple(map, prefix + "ClusterCIDR", this.ClusterCIDR);
            this.SetParamSimple(map, prefix + "NetworkType", this.NetworkType);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamSimple(map, prefix + "AS", this.AS);
            this.SetParamSimple(map, prefix + "SwitchIP", this.SwitchIP);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "FailedReason", this.FailedReason);
            this.SetParamSimple(map, prefix + "Master", this.Master);
            this.SetParamSimple(map, prefix + "Proxy", this.Proxy);
            this.SetParamArrayObj(map, prefix + "Progress.", this.Progress);
            this.SetParamSimple(map, prefix + "EnabledPublicConnect", this.EnabledPublicConnect);
            this.SetParamSimple(map, prefix + "PublicConnectUrl", this.PublicConnectUrl);
            this.SetParamSimple(map, prefix + "PublicCustomDomain", this.PublicCustomDomain);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

