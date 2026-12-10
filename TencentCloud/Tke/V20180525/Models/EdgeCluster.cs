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

    public class EdgeCluster : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 集群Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// 集群名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterName")]
        public string ClusterName{ get; set; }

        /// <summary>
        /// Vpc Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// 集群pod cidr
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodCIDR")]
        public string PodCIDR{ get; set; }

        /// <summary>
        /// 集群 service cidr
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceCIDR")]
        public string ServiceCIDR{ get; set; }

        /// <summary>
        /// k8s 版本号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("K8SVersion")]
        public string K8SVersion{ get; set; }

        /// <summary>
        /// 集群状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 集群描述信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterDesc")]
        public string ClusterDesc{ get; set; }

        /// <summary>
        /// 集群创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// 边缘集群版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EdgeClusterVersion")]
        public string EdgeClusterVersion{ get; set; }

        /// <summary>
        /// 节点最大Pod数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxNodePodNum")]
        public long? MaxNodePodNum{ get; set; }

        /// <summary>
        /// 集群高级设置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterAdvancedSettings")]
        public EdgeClusterAdvancedSettings ClusterAdvancedSettings{ get; set; }

        /// <summary>
        /// 边缘容器集群级别
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public string Level{ get; set; }

        /// <summary>
        /// 是否支持自动提升集群配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoUpgradeClusterLevel")]
        public bool? AutoUpgradeClusterLevel{ get; set; }

        /// <summary>
        /// 集群付费模式，支持POSTPAID_BY_HOUR或者PREPAID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargeType")]
        public string ChargeType{ get; set; }

        /// <summary>
        /// 边缘集群组件的版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EdgeVersion")]
        public string EdgeVersion{ get; set; }

        /// <summary>
        /// 集群绑定的云标签
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagSpecification")]
        public TagSpecification TagSpecification{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "ClusterName", this.ClusterName);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "PodCIDR", this.PodCIDR);
            this.SetParamSimple(map, prefix + "ServiceCIDR", this.ServiceCIDR);
            this.SetParamSimple(map, prefix + "K8SVersion", this.K8SVersion);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ClusterDesc", this.ClusterDesc);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "EdgeClusterVersion", this.EdgeClusterVersion);
            this.SetParamSimple(map, prefix + "MaxNodePodNum", this.MaxNodePodNum);
            this.SetParamObj(map, prefix + "ClusterAdvancedSettings.", this.ClusterAdvancedSettings);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamSimple(map, prefix + "AutoUpgradeClusterLevel", this.AutoUpgradeClusterLevel);
            this.SetParamSimple(map, prefix + "ChargeType", this.ChargeType);
            this.SetParamSimple(map, prefix + "EdgeVersion", this.EdgeVersion);
            this.SetParamObj(map, prefix + "TagSpecification.", this.TagSpecification);
        }
    }
}

