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

    public class TopicConsumeStats : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 主题名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Topic")]
        public string Topic{ get; set; }

        /// <summary>
        /// 主题类型，枚举值如下：
        /// 
        /// - UNSPECIFIED：未指定
        /// - NORMAL：普通消息
        /// - FIFO：顺序消息
        /// - DELAY：延时消息
        /// - TRANSACTION：事务消息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicType")]
        public string TopicType{ get; set; }

        /// <summary>
        /// 单节点主题队列数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueueNum")]
        public long? QueueNum{ get; set; }

        /// <summary>
        /// 消费堆积
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerLag")]
        public long? ConsumerLag{ get; set; }

        /// <summary>
        /// 订阅规则，`*`表示订阅全部TAG
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubString")]
        public string SubString{ get; set; }

        /// <summary>
        /// 最后消费进度更新时间，**Unix时间戳（毫秒）**
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastUpdateTime")]
        public long? LastUpdateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Topic", this.Topic);
            this.SetParamSimple(map, prefix + "TopicType", this.TopicType);
            this.SetParamSimple(map, prefix + "QueueNum", this.QueueNum);
            this.SetParamSimple(map, prefix + "ConsumerLag", this.ConsumerLag);
            this.SetParamSimple(map, prefix + "SubString", this.SubString);
            this.SetParamSimple(map, prefix + "LastUpdateTime", this.LastUpdateTime);
        }
    }
}

