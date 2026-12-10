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

namespace TencentCloud.Waf.V20180125.Models
{
    using System.Collections.Generic;

    public class CreatePostCLSFlowRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 投递的CLS所在区域，默认为ap-shanghai
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CLSRegion")]
        public string CLSRegion{ get; set; }

        /// <summary>
        /// 投递的CLS所在日志集合名称，默认为 waf_post_logset
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogsetName")]
        public string LogsetName{ get; set; }

        /// <summary>
        /// 1-访问日志，2-攻击日志，默认为访问日志。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogType")]
        public long? LogType{ get; set; }

        /// <summary>
        /// 投递的CLS所在日志主题的名称，默认为 waf_post_logtopic
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogTopicName")]
        public string LogTopicName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CLSRegion", this.CLSRegion);
            this.SetParamSimple(map, prefix + "LogsetName", this.LogsetName);
            this.SetParamSimple(map, prefix + "LogType", this.LogType);
            this.SetParamSimple(map, prefix + "LogTopicName", this.LogTopicName);
        }
    }
}

