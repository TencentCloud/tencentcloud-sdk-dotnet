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

    public class CreateConsumerGroupRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 腾讯云 RocketMQ 实例 ID，从 [DescribeFusionInstanceList](https://cloud.tencent.com/document/api/1493/106745) 接口或控制台获得。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>最大重试次数，取值范围0～1000</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxRetryTimes")]
        public long? MaxRetryTimes{ get; set; }

        /// <summary>
        /// <p>是否开启消费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumeEnable")]
        public bool? ConsumeEnable{ get; set; }

        /// <summary>
        /// <p>顺序投递：true<br>并发投递：false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumeMessageOrderly")]
        public bool? ConsumeMessageOrderly{ get; set; }

        /// <summary>
        /// 消费组名称，从 [DescribeConsumerGroupList](https://cloud.tencent.com/document/api/1493/101535) 接口返回的 [ConsumeGroupItem](https://cloud.tencent.com/document/api/1493/96031#ConsumeGroupItem) 或控制台获得。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerGroup")]
        public string ConsumerGroup{ get; set; }

        /// <summary>
        /// <p>备注信息，最多 128 个字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// <p>标签列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagList")]
        public Tag[] TagList{ get; set; }

        /// <summary>
        /// <p>重试策略</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetryPolicy")]
        public RetryPolicy RetryPolicy{ get; set; }

        /// <summary>
        /// <p>轻量主题</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LiteTopic")]
        public string LiteTopic{ get; set; }

        /// <summary>
        /// <p>自定义死信 Topic</p><p>非必选，死信消息默认投递到系统死信 Topic</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeadLetterTargetTopic")]
        public string DeadLetterTargetTopic{ get; set; }

        /// <summary>
        /// <p>是否开启通配符订阅</p><p>默认值：false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LiteSubWildcard")]
        public bool? LiteSubWildcard{ get; set; }

        /// <summary>
        /// <p>轻量消息的订阅模式</p><p>枚举值：</p><ul><li>Shared： 共享模式</li><li>Exclusive： 排他模式</li></ul><p>默认值：Shared</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LiteSubModel")]
        public string LiteSubModel{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "MaxRetryTimes", this.MaxRetryTimes);
            this.SetParamSimple(map, prefix + "ConsumeEnable", this.ConsumeEnable);
            this.SetParamSimple(map, prefix + "ConsumeMessageOrderly", this.ConsumeMessageOrderly);
            this.SetParamSimple(map, prefix + "ConsumerGroup", this.ConsumerGroup);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamArrayObj(map, prefix + "TagList.", this.TagList);
            this.SetParamObj(map, prefix + "RetryPolicy.", this.RetryPolicy);
            this.SetParamSimple(map, prefix + "LiteTopic", this.LiteTopic);
            this.SetParamSimple(map, prefix + "DeadLetterTargetTopic", this.DeadLetterTargetTopic);
            this.SetParamSimple(map, prefix + "LiteSubWildcard", this.LiteSubWildcard);
            this.SetParamSimple(map, prefix + "LiteSubModel", this.LiteSubModel);
        }
    }
}

