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

    public class SendCmqMsgRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 队列名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueueName")]
        public string QueueName{ get; set; }

        /// <summary>
        /// 消息内容
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MsgContent")]
        public string MsgContent{ get; set; }

        /// <summary>
        /// 延迟时间。单位为秒，默认值为0秒，最大不能超过队列配置的消息最长未确认时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DelaySeconds")]
        public long? DelaySeconds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "QueueName", this.QueueName);
            this.SetParamSimple(map, prefix + "MsgContent", this.MsgContent);
            this.SetParamSimple(map, prefix + "DelaySeconds", this.DelaySeconds);
        }
    }
}

