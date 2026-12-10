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

namespace TencentCloud.Ckafka.V20190819.Models
{
    using System.Collections.Generic;

    public class SubscribedInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 订阅的主题名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicName")]
        public string TopicName{ get; set; }

        /// <summary>
        /// 订阅的分区
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Partition")]
        public long?[] Partition{ get; set; }

        /// <summary>
        /// 分区offset信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PartitionOffset")]
        public PartitionOffset[] PartitionOffset{ get; set; }

        /// <summary>
        /// 订阅的主题ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicId")]
        public string TopicId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TopicName", this.TopicName);
            this.SetParamArraySimple(map, prefix + "Partition.", this.Partition);
            this.SetParamArrayObj(map, prefix + "PartitionOffset.", this.PartitionOffset);
            this.SetParamSimple(map, prefix + "TopicId", this.TopicId);
        }
    }
}

