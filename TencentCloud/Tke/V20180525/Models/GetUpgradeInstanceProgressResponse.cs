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

    public class GetUpgradeInstanceProgressResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 升级节点总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Total")]
        public long? Total{ get; set; }

        /// <summary>
        /// 已升级节点总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Done")]
        public long? Done{ get; set; }

        /// <summary>
        /// 升级任务生命周期
        /// 
        /// pending 还未开始
        /// process 运行中
        /// paused 已停止
        /// pauing 正在停止
        /// done  已完成
        /// timeout 已超时
        /// aborted 已取消
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LifeState")]
        public string LifeState{ get; set; }

        /// <summary>
        /// 各节点升级进度详情
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Instances")]
        public InstanceUpgradeProgressItem[] Instances{ get; set; }

        /// <summary>
        /// 集群当前状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterStatus")]
        public InstanceUpgradeClusterStatus ClusterStatus{ get; set; }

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
            this.SetParamSimple(map, prefix + "Total", this.Total);
            this.SetParamSimple(map, prefix + "Done", this.Done);
            this.SetParamSimple(map, prefix + "LifeState", this.LifeState);
            this.SetParamArrayObj(map, prefix + "Instances.", this.Instances);
            this.SetParamObj(map, prefix + "ClusterStatus.", this.ClusterStatus);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

