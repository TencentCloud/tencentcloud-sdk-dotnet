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

    public class QueueInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>队列ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public long? Id{ get; set; }

        /// <summary>
        /// <p>不可变的Code</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueueName")]
        public string QueueName{ get; set; }

        /// <summary>
        /// <p>队列别名（用户可改显示名）；alias 为空时回落为 QueueName</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Alias")]
        public string Alias{ get; set; }

        /// <summary>
        /// <p>资源用量列表</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceUsage")]
        public ResourceUsage[] ResourceUsage{ get; set; }

        /// <summary>
        /// <p>队列各资源类型的实时余量（总量 / 已用量 / 可用量）。由 Kueue Prometheus 指标实时计算；监控关闭或查询失败时为 null，字段省略不返回</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceQuotas")]
        public QueueResourceQuota[] ResourceQuotas{ get; set; }

        /// <summary>
        /// <p>队列描述</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>是否为默认队列</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDefault")]
        public long? IsDefault{ get; set; }

        /// <summary>
        /// <p>队列类型：1-独占型，2-共享型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueueType")]
        public long? QueueType{ get; set; }

        /// <summary>
        /// <p>队列混合计费弹性状态（由队列开关与分区按量身份状态派生）</p><p>枚举值：</p><ul><li>NONE：未开通</li><li>PENDING：已提交开通，等待分区按量身份创建完成</li><li>ENABLED：已开通，分区按量身份运行中</li><li>FROZEN：已开通，但分区按量身份非运行中（欠费冻结等），弹性量已清零，恢复前不可扩容</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HybridElasticStatus")]
        public string HybridElasticStatus{ get; set; }

        /// <summary>
        /// <p>队列级混合弹性上限（CU），开通（HybridElasticEnabled=true）/修改（MaxElasticCu）时指定</p><p>仅 PENDING / ENABLED / FROZEN 状态的队列返回；未开通（NONE）或已关闭（自然回落中）时省略</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxElasticCu")]
        public long? MaxElasticCu{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "QueueName", this.QueueName);
            this.SetParamSimple(map, prefix + "Alias", this.Alias);
            this.SetParamArrayObj(map, prefix + "ResourceUsage.", this.ResourceUsage);
            this.SetParamArrayObj(map, prefix + "ResourceQuotas.", this.ResourceQuotas);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "IsDefault", this.IsDefault);
            this.SetParamSimple(map, prefix + "QueueType", this.QueueType);
            this.SetParamSimple(map, prefix + "HybridElasticStatus", this.HybridElasticStatus);
            this.SetParamSimple(map, prefix + "MaxElasticCu", this.MaxElasticCu);
        }
    }
}

