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

namespace TencentCloud.Trocket.V20230308.Models
{
    using System.Collections.Generic;

    public class DescribeMessageResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>消息体</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Body")]
        public string Body{ get; set; }

        /// <summary>
        /// <p>详情参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Properties")]
        public string Properties{ get; set; }

        /// <summary>
        /// <p>生产时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProduceTime")]
        public string ProduceTime{ get; set; }

        /// <summary>
        /// <p>消息ID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MessageId")]
        public string MessageId{ get; set; }

        /// <summary>
        /// <p>生产者地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProducerAddr")]
        public string ProducerAddr{ get; set; }

        /// <summary>
        /// <p>消息消费情况列表</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MessageTracks")]
        public MessageTrackItem[] MessageTracks{ get; set; }

        /// <summary>
        /// <p>主题名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShowTopicName")]
        public string ShowTopicName{ get; set; }

        /// <summary>
        /// <p>轻量主题名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LiteTopic")]
        public string LiteTopic{ get; set; }

        /// <summary>
        /// <p>消息消费情况列表总条数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MessageTracksCount")]
        public long? MessageTracksCount{ get; set; }

        /// <summary>
        /// <p>5.x 时间轮定时消息状态，仅在查询定时消息（命中 RMQ_SYS_WHEEL_TIMER）时返回。枚举值：PENDING（未到期）、DELIVERED（已到期投递）、RECALLED（已撤回）、NOT_FOUND（消息不存在）、UNSUPPORTED（该消息类型不支持状态查询，如 4.x DelayLevel 延迟消息）。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DelayMessageStatus")]
        public string DelayMessageStatus{ get; set; }

        /// <summary>
        /// <p>同 UniqKey/MsgId 命中的消息总条数，为 0 时表示没有重复消息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DuplicateMessagesCount")]
        public long? DuplicateMessagesCount{ get; set; }

        /// <summary>
        /// <p>同 UniqKey/MsgId 命中的其它消息列表</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DuplicateMessages")]
        public DuplicateMessageItem[] DuplicateMessages{ get; set; }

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
            this.SetParamSimple(map, prefix + "Body", this.Body);
            this.SetParamSimple(map, prefix + "Properties", this.Properties);
            this.SetParamSimple(map, prefix + "ProduceTime", this.ProduceTime);
            this.SetParamSimple(map, prefix + "MessageId", this.MessageId);
            this.SetParamSimple(map, prefix + "ProducerAddr", this.ProducerAddr);
            this.SetParamArrayObj(map, prefix + "MessageTracks.", this.MessageTracks);
            this.SetParamSimple(map, prefix + "ShowTopicName", this.ShowTopicName);
            this.SetParamSimple(map, prefix + "LiteTopic", this.LiteTopic);
            this.SetParamSimple(map, prefix + "MessageTracksCount", this.MessageTracksCount);
            this.SetParamSimple(map, prefix + "DelayMessageStatus", this.DelayMessageStatus);
            this.SetParamSimple(map, prefix + "DuplicateMessagesCount", this.DuplicateMessagesCount);
            this.SetParamArrayObj(map, prefix + "DuplicateMessages.", this.DuplicateMessages);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

