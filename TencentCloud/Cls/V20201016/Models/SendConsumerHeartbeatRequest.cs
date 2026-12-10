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

namespace TencentCloud.Cls.V20201016.Models
{
    using System.Collections.Generic;

    public class SendConsumerHeartbeatRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 上报心跳的消费组标识
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerGroup")]
        public string ConsumerGroup{ get; set; }

        /// <summary>
        /// 上报心跳的消费者名称
        /// （字母数字下划线，不允许数字、_开头， 长度小于256）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Consumer")]
        public string Consumer{ get; set; }

        /// <summary>
        /// 日志集ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogsetId")]
        public string LogsetId{ get; set; }

        /// <summary>
        /// topic 分区信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicPartitionsInfo")]
        public TopicPartitionInfo[] TopicPartitionsInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ConsumerGroup", this.ConsumerGroup);
            this.SetParamSimple(map, prefix + "Consumer", this.Consumer);
            this.SetParamSimple(map, prefix + "LogsetId", this.LogsetId);
            this.SetParamArrayObj(map, prefix + "TopicPartitionsInfo.", this.TopicPartitionsInfo);
        }
    }
}

