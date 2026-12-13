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

    public class CreateRocketMQGroupV2Request : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>消费组名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public string GroupId{ get; set; }

        /// <summary>
        /// <p>消费组所在的命名空间，4.x 通用集群命名空间固定为: tdmq_default</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Namespace")]
        public string Namespace{ get; set; }

        /// <summary>
        /// <p>是否开启消费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadEnable")]
        public bool? ReadEnable{ get; set; }

        /// <summary>
        /// <p>是否开启广播消费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BroadcastEnable")]
        public bool? BroadcastEnable{ get; set; }

        /// <summary>
        /// <p>集群ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// <p>备注</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// <p>Group类型（TCP/HTTP）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupType")]
        public string GroupType{ get; set; }

        /// <summary>
        /// <p>Group最大重试次数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetryMaxTimes")]
        public ulong? RetryMaxTimes{ get; set; }

        /// <summary>
        /// <p>标签列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagList")]
        public Tag[] TagList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "Namespace", this.Namespace);
            this.SetParamSimple(map, prefix + "ReadEnable", this.ReadEnable);
            this.SetParamSimple(map, prefix + "BroadcastEnable", this.BroadcastEnable);
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "GroupType", this.GroupType);
            this.SetParamSimple(map, prefix + "RetryMaxTimes", this.RetryMaxTimes);
            this.SetParamArrayObj(map, prefix + "TagList.", this.TagList);
        }
    }
}

