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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class ModifyDspmLogDeliveryTypeRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 日志类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogType")]
        public long? LogType{ get; set; }

        /// <summary>
        /// 投递的topicid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicId")]
        public string TopicId{ get; set; }

        /// <summary>
        /// 投递的topicname
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicName")]
        public string TopicName{ get; set; }

        /// <summary>
        /// <p>集团账号的成员id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LogType", this.LogType);
            this.SetParamSimple(map, prefix + "TopicId", this.TopicId);
            this.SetParamSimple(map, prefix + "TopicName", this.TopicName);
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
        }
    }
}

