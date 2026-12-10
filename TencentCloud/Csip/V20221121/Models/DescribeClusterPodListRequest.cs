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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class DescribeClusterPodListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>集群资产 id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterAssetId")]
        [System.Obsolete]
        public string ClusterAssetId{ get; set; }

        /// <summary>
        /// <p>集团账号的成员id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }

        /// <summary>
        /// <p>通用过滤条件列表。支持的过滤字段：<br>PodName：Pod名称，模糊匹配。<br>PodIPs：Pod IP，模糊匹配。<br>RunStatus：Pod运行状态，精确匹配。取值：Pending、Running、Succeeded、Failed、Unknown。<br>NodeUniqueID：所属节点唯一ID，精确匹配。<br>InstanceId：所属节点实例ID，精确匹配。<br>WorkloadName：负载名称，模糊匹配。<br>WorkloadType：负载类型，精确匹配（如 DaemonSet/Deployment/StatefulSet/Job/CronJob/ReplicaSet 等）。<br>Namespace：命名空间，精确匹配。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filter")]
        public Filter Filter{ get; set; }

        /// <summary>
        /// <p>集群ca证书md5值，集群的唯一标识</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterCaMD5")]
        public string ClusterCaMD5{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterAssetId", this.ClusterAssetId);
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
            this.SetParamObj(map, prefix + "Filter.", this.Filter);
            this.SetParamSimple(map, prefix + "ClusterCaMD5", this.ClusterCaMD5);
        }
    }
}

