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

namespace TencentCloud.Tdmq.V20200217.Models
{
    using System.Collections.Generic;

    public class CreateTopicRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 环境（命名空间）名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvironmentId")]
        public string EnvironmentId{ get; set; }

        /// <summary>
        /// 主题名，不支持中字以及除了短线和下划线外的特殊字符且不超过64个字符。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicName")]
        public string TopicName{ get; set; }

        /// <summary>
        /// 入参为1，即是创建非分区topic，无分区；入参大于1，表示分区topic的分区数，最大不允许超过32。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Partitions")]
        public ulong? Partitions{ get; set; }

        /// <summary>
        /// Pulsar 集群的ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// 备注，128字符以内。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// 该入参将逐步弃用，可切换至PulsarTopicType参数
        /// 0： 普通消息；
        /// 1 ：全局顺序消息；
        /// 2 ：局部顺序消息；
        /// 3 ：重试队列；
        /// 4 ：死信队列。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicType")]
        public ulong? TopicType{ get; set; }

        /// <summary>
        /// Pulsar 主题类型
        /// 0: 非持久非分区
        /// 1: 非持久分区
        /// 2: 持久非分区
        /// 3: 持久分区
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PulsarTopicType")]
        public long? PulsarTopicType{ get; set; }

        /// <summary>
        /// 未消费消息过期时间，单位：秒，取值范围：60秒~15天。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MsgTTL")]
        public ulong? MsgTTL{ get; set; }

        /// <summary>
        /// 不传默认是原生策略，DefaultPolicy表示当订阅下达到最大未确认消息数 5000 时，服务端将不再向当前订阅下的所有消费者推送消息，DynamicPolicy表示动态调整订阅下的最大未确认消息数，具体配额是在 5000 和消费者数量*20之间取最大值。每个消费者默认最大 unack 消息数为 20，超过该限制时仅影响该消费者，不影响其他消费者。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnackPolicy")]
        public string UnackPolicy{ get; set; }

        /// <summary>
        /// 是否开启异常消费者隔离
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsolateConsumerEnable")]
        public bool? IsolateConsumerEnable{ get; set; }

        /// <summary>
        /// 消费者 Ack 超时时间，单位：秒，范围60-（3600*24）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AckTimeOut")]
        public long? AckTimeOut{ get; set; }

        /// <summary>
        /// Pulsar主题消息类型0: 混合消息1:普通消息2:延迟消息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PulsarTopicMessageType")]
        public long? PulsarTopicMessageType{ get; set; }

        /// <summary>
        /// 主题标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// defaultPolicy/timingwheelPolicy不传默认是社区版本延迟消息策略
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DelayMessagePolicy")]
        public string DelayMessagePolicy{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EnvironmentId", this.EnvironmentId);
            this.SetParamSimple(map, prefix + "TopicName", this.TopicName);
            this.SetParamSimple(map, prefix + "Partitions", this.Partitions);
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "TopicType", this.TopicType);
            this.SetParamSimple(map, prefix + "PulsarTopicType", this.PulsarTopicType);
            this.SetParamSimple(map, prefix + "MsgTTL", this.MsgTTL);
            this.SetParamSimple(map, prefix + "UnackPolicy", this.UnackPolicy);
            this.SetParamSimple(map, prefix + "IsolateConsumerEnable", this.IsolateConsumerEnable);
            this.SetParamSimple(map, prefix + "AckTimeOut", this.AckTimeOut);
            this.SetParamSimple(map, prefix + "PulsarTopicMessageType", this.PulsarTopicMessageType);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "DelayMessagePolicy", this.DelayMessagePolicy);
        }
    }
}

