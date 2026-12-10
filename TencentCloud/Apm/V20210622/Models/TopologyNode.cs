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

namespace TencentCloud.Apm.V20210622.Models
{
    using System.Collections.Generic;

    public class TopologyNode : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>错误率</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrRate")]
        public float? ErrRate{ get; set; }

        /// <summary>
        /// <p>节点类型</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Kind")]
        public string Kind{ get; set; }

        /// <summary>
        /// <p>节点名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>节点权重</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Weight")]
        public float? Weight{ get; set; }

        /// <summary>
        /// <p>节点颜色</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Color")]
        public string Color{ get; set; }

        /// <summary>
        /// <p>响应时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Duration")]
        public float? Duration{ get; set; }

        /// <summary>
        /// <p>吞吐量</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Qps")]
        public float? Qps{ get; set; }

        /// <summary>
        /// <p>节点类型</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>节点ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// <p>节点大小</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Size")]
        public string Size{ get; set; }

        /// <summary>
        /// <p>节点是否为组件类型</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsModule")]
        public bool? IsModule{ get; set; }

        /// <summary>
        /// <p>节点位置信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Position")]
        public Position Position{ get; set; }

        /// <summary>
        /// <p>节点标签</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public ApmTag[] Tags{ get; set; }

        /// <summary>
        /// <p>节点是否可以下钻</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CanDrillDown")]
        public bool? CanDrillDown{ get; set; }

        /// <summary>
        /// <p>资源层信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resource")]
        public Resource Resource{ get; set; }

        /// <summary>
        /// <p>拓扑节点视图名字</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeView")]
        public string NodeView{ get; set; }

        /// <summary>
        /// <p>MQ 消费者视角的响应时间 ms</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerDuration")]
        public float? ConsumerDuration{ get; set; }

        /// <summary>
        /// <p>MQ 消费者视角的错误率 %</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerErrRate")]
        public float? ConsumerErrRate{ get; set; }

        /// <summary>
        /// <p>MQ 消费者视角的吞吐量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerQps")]
        public float? ConsumerQps{ get; set; }

        /// <summary>
        /// <p>应用 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceId")]
        [System.Obsolete]
        public string ServiceId{ get; set; }

        /// <summary>
        /// <p>调用次数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReqCnt")]
        public long? ReqCnt{ get; set; }

        /// <summary>
        /// <p>消息队列消费者视角的调用次数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerReqCnt")]
        public long? ConsumerReqCnt{ get; set; }

        /// <summary>
        /// <p>应用 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceID")]
        public string ServiceID{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ErrRate", this.ErrRate);
            this.SetParamSimple(map, prefix + "Kind", this.Kind);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Weight", this.Weight);
            this.SetParamSimple(map, prefix + "Color", this.Color);
            this.SetParamSimple(map, prefix + "Duration", this.Duration);
            this.SetParamSimple(map, prefix + "Qps", this.Qps);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Size", this.Size);
            this.SetParamSimple(map, prefix + "IsModule", this.IsModule);
            this.SetParamObj(map, prefix + "Position.", this.Position);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "CanDrillDown", this.CanDrillDown);
            this.SetParamObj(map, prefix + "Resource.", this.Resource);
            this.SetParamSimple(map, prefix + "NodeView", this.NodeView);
            this.SetParamSimple(map, prefix + "ConsumerDuration", this.ConsumerDuration);
            this.SetParamSimple(map, prefix + "ConsumerErrRate", this.ConsumerErrRate);
            this.SetParamSimple(map, prefix + "ConsumerQps", this.ConsumerQps);
            this.SetParamSimple(map, prefix + "ServiceId", this.ServiceId);
            this.SetParamSimple(map, prefix + "ReqCnt", this.ReqCnt);
            this.SetParamSimple(map, prefix + "ConsumerReqCnt", this.ConsumerReqCnt);
            this.SetParamSimple(map, prefix + "ServiceID", this.ServiceID);
        }
    }
}

