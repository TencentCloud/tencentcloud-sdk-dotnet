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

    public class GroupPartitionInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 分区id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PartitionId")]
        public long? PartitionId{ get; set; }

        /// <summary>
        /// 分区最新数据时间戳，单位：s
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CommitTimestamp")]
        public long? CommitTimestamp{ get; set; }

        /// <summary>
        /// 消费者
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Consumer")]
        public string Consumer{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PartitionId", this.PartitionId);
            this.SetParamSimple(map, prefix + "CommitTimestamp", this.CommitTimestamp);
            this.SetParamSimple(map, prefix + "Consumer", this.Consumer);
        }
    }
}

