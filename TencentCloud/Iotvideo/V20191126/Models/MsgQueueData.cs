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

namespace TencentCloud.Iotvideo.V20191126.Models
{
    using System.Collections.Generic;

    public class MsgQueueData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 消息队列类型 1：CMQ 2：kafka
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MsgQueueType")]
        public ulong? MsgQueueType{ get; set; }

        /// <summary>
        /// 消息类型列表，整型值（0-31）之间以“,”分隔
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MsgType")]
        public string MsgType{ get; set; }

        /// <summary>
        /// 主题名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Topic")]
        public string Topic{ get; set; }

        /// <summary>
        /// 实例名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Instance")]
        public string Instance{ get; set; }

        /// <summary>
        /// 消息地域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MsgRegion")]
        public string MsgRegion{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MsgQueueType", this.MsgQueueType);
            this.SetParamSimple(map, prefix + "MsgType", this.MsgType);
            this.SetParamSimple(map, prefix + "Topic", this.Topic);
            this.SetParamSimple(map, prefix + "Instance", this.Instance);
            this.SetParamSimple(map, prefix + "MsgRegion", this.MsgRegion);
        }
    }
}

