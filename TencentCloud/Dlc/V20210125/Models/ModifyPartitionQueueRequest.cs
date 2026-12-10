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
    using System.Collections.Generic;

    public class ModifyPartitionQueueRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>资源队列ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public long? Id{ get; set; }

        /// <summary>
        /// <p>分区编码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PartitionCode")]
        public string PartitionCode{ get; set; }

        /// <summary>
        /// <p>队列编码（不可变 code）：可选。传入时作为与 Id 定位记录的一致性校验键，传入值必须与队列当前 QueueName 一致，不参与更新；携带混合弹性参数（HybridElasticEnabled 或 MaxElasticCu）时必传，否则返回 InvalidParameterValue.QueueNameRequiredForHybridElastic</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueueName")]
        public string QueueName{ get; set; }

        /// <summary>
        /// <p>队列别名（显示名）：透传时更新，未透传时保持不变。可与其它队列重复</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Alias")]
        public string Alias{ get; set; }

        /// <summary>
        /// <p>队列描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>资源规格列表，定义队列的资源类型及大小范围。条件必填：修改配额或队列类型时必传；仅修改弹性上限（只传 MaxElasticCu）时可省略</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceUsages")]
        public ResourceUsage[] ResourceUsages{ get; set; }

        /// <summary>
        /// <p>队列类型：1-独占型，2-共享型。条件必填：修改配额或队列类型时必传；仅修改弹性上限（只传 MaxElasticCu）时可省略</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueueType")]
        public long? QueueType{ get; set; }

        /// <summary>
        /// <p>队列混合弹性上限（CU，可选）：HybridElasticEnabled=true（开通）时必传；只传本字段（不传开关）时仅已开通混合弹性的队列允许修改。须大于 0、为采购对齐单元的整数倍且不超过全局护栏 hybrid_elastic_max_cu。仅传 MaxElasticCu（不传 QueueType / ResourceUsages / HybridElasticEnabled）时只更新上限，不触发队列配额刷新；已有弹性量高于新上限时不会被立即缩减，由后续缩容决策自然回落</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxElasticCu")]
        public long? MaxElasticCu{ get; set; }

        /// <summary>
        /// <p>混合弹性开关（可选）：true=开通混合弹性（须同时传 MaxElasticCu；身份已存在直接生效，否则首开下单，ON 状态队列幂等更新上限）；false=关闭（停止该队列的扩容信号，已有弹性量与机器由缩容自然回落，计量上报不受影响；待回调状态拒绝）。开关操作必须是纯弹性请求：不得与 QueueType / ResourceUsages / Alias / Description 同传。仅独占型非 default 队列允许携带混合弹性参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HybridElasticEnabled")]
        public bool? HybridElasticEnabled{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "PartitionCode", this.PartitionCode);
            this.SetParamSimple(map, prefix + "QueueName", this.QueueName);
            this.SetParamSimple(map, prefix + "Alias", this.Alias);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamArrayObj(map, prefix + "ResourceUsages.", this.ResourceUsages);
            this.SetParamSimple(map, prefix + "QueueType", this.QueueType);
            this.SetParamSimple(map, prefix + "MaxElasticCu", this.MaxElasticCu);
            this.SetParamSimple(map, prefix + "HybridElasticEnabled", this.HybridElasticEnabled);
        }
    }
}

