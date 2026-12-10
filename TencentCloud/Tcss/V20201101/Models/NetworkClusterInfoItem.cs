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

namespace TencentCloud.Tcss.V20201101.Models
{
    using System.Collections.Generic;

    public class NetworkClusterInfoItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 集群id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// 集群名字
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterName")]
        public string ClusterName{ get; set; }

        /// <summary>
        /// 集群版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterVersion")]
        public string ClusterVersion{ get; set; }

        /// <summary>
        /// 集群操作系统
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterOs")]
        public string ClusterOs{ get; set; }

        /// <summary>
        /// 集群类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterType")]
        public string ClusterType{ get; set; }

        /// <summary>
        /// 集群区域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// 集群网络插件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkPolicyPlugin")]
        public string NetworkPolicyPlugin{ get; set; }

        /// <summary>
        /// 集群状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterStatus")]
        public string ClusterStatus{ get; set; }

        /// <summary>
        /// 总策略数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalRuleCount")]
        public long? TotalRuleCount{ get; set; }

        /// <summary>
        /// 已开启策略数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableRuleCount")]
        public long? EnableRuleCount{ get; set; }

        /// <summary>
        /// 集群网络插件状态，正常：Running 不正常：Error
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkPolicyPluginStatus")]
        public string NetworkPolicyPluginStatus{ get; set; }

        /// <summary>
        /// 集群网络插件错误信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkPolicyPluginError")]
        public string NetworkPolicyPluginError{ get; set; }

        /// <summary>
        /// 容器网络插件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterNetworkSettings")]
        public string ClusterNetworkSettings{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "ClusterName", this.ClusterName);
            this.SetParamSimple(map, prefix + "ClusterVersion", this.ClusterVersion);
            this.SetParamSimple(map, prefix + "ClusterOs", this.ClusterOs);
            this.SetParamSimple(map, prefix + "ClusterType", this.ClusterType);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "NetworkPolicyPlugin", this.NetworkPolicyPlugin);
            this.SetParamSimple(map, prefix + "ClusterStatus", this.ClusterStatus);
            this.SetParamSimple(map, prefix + "TotalRuleCount", this.TotalRuleCount);
            this.SetParamSimple(map, prefix + "EnableRuleCount", this.EnableRuleCount);
            this.SetParamSimple(map, prefix + "NetworkPolicyPluginStatus", this.NetworkPolicyPluginStatus);
            this.SetParamSimple(map, prefix + "NetworkPolicyPluginError", this.NetworkPolicyPluginError);
            this.SetParamSimple(map, prefix + "ClusterNetworkSettings", this.ClusterNetworkSettings);
        }
    }
}

