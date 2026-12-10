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

    public class PostCLSFlowInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>投递流唯一ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowId")]
        public long? FlowId{ get; set; }

        /// <summary>
        /// <p>1-访问日志 2-攻击日志</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogType")]
        public long? LogType{ get; set; }

        /// <summary>
        /// <p>状态 0-为关闭 1-为启用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// <p>CLS所在区域</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CLSRegion")]
        public string CLSRegion{ get; set; }

        /// <summary>
        /// <p>CLS日志集合名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogsetName")]
        public string LogsetName{ get; set; }

        /// <summary>
        /// <p>CLS日志集合ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogsetID")]
        public string LogsetID{ get; set; }

        /// <summary>
        /// <p>CLS日志主题名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogTopicName")]
        public string LogTopicName{ get; set; }

        /// <summary>
        /// <p>CLS日志集合ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogTopicID")]
        public string LogTopicID{ get; set; }

        /// <summary>
        /// <p>写配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WriteConfig")]
        public FieldWriteConfig WriteConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FlowId", this.FlowId);
            this.SetParamSimple(map, prefix + "LogType", this.LogType);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "CLSRegion", this.CLSRegion);
            this.SetParamSimple(map, prefix + "LogsetName", this.LogsetName);
            this.SetParamSimple(map, prefix + "LogsetID", this.LogsetID);
            this.SetParamSimple(map, prefix + "LogTopicName", this.LogTopicName);
            this.SetParamSimple(map, prefix + "LogTopicID", this.LogTopicID);
            this.SetParamObj(map, prefix + "WriteConfig.", this.WriteConfig);
        }
    }
}

