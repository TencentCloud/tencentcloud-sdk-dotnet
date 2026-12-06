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

namespace TencentCloud.Dlc.V20210125.Models
{
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using TencentCloud.Common;

    public class CreatePartitionQueueRequest : AbstractModel
    {
        
        /// <summary>
        /// <p>分区编码</p>
        /// </summary>
        [JsonProperty("PartitionCode")]
        public string PartitionCode{ get; set; }

        /// <summary>
        /// <p>资源规格列表，定义队列的资源类型及大小范围</p>
        /// </summary>
        [JsonProperty("ResourceUsages")]
        public ResourceUsage[] ResourceUsages{ get; set; }

        /// <summary>
        /// <p>队列类型：1-独占型，2-共享型</p>
        /// </summary>
        [JsonProperty("QueueType")]
        public long? QueueType{ get; set; }

        /// <summary>
        /// <p>队列名称</p>
        /// </summary>
        [JsonProperty("QueueName")]
        public string QueueName{ get; set; }

        /// <summary>
        /// <p>队列别名（显示名）：用户可见、可修改；未提供时等于最终 QueueName。可与其它队列重复</p>
        /// </summary>
        [JsonProperty("Alias")]
        public string Alias{ get; set; }

        /// <summary>
        /// <p>队列描述</p>
        /// </summary>
        [JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>创建同时开通混合弹性（可选，仅 true 生效）：开通后队列可按需弹性扩容，超出包月配额部分按量计费。仅独占型（QueueType=1）且单一标准 CU 计费项的队列允许开通，共享型携带返回 InvalidParameterValue.HybridQueueNotExclusive</p>
        /// </summary>
        [JsonProperty("HybridElasticEnabled")]
        public bool? HybridElasticEnabled{ get; set; }

        /// <summary>
        /// <p>混合弹性上限（CU，可选）：HybridElasticEnabled=true 时必传；须大于 0、为采购对齐单元的整数倍且不超过全局护栏 hybrid_elastic_max_cu</p>
        /// </summary>
        [JsonProperty("MaxElasticCu")]
        public long? MaxElasticCu{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PartitionCode", this.PartitionCode);
            this.SetParamArrayObj(map, prefix + "ResourceUsages.", this.ResourceUsages);
            this.SetParamSimple(map, prefix + "QueueType", this.QueueType);
            this.SetParamSimple(map, prefix + "QueueName", this.QueueName);
            this.SetParamSimple(map, prefix + "Alias", this.Alias);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "HybridElasticEnabled", this.HybridElasticEnabled);
            this.SetParamSimple(map, prefix + "MaxElasticCu", this.MaxElasticCu);
        }
    }
}

