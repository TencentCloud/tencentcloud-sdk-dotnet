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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class SourceAlert : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Source ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceId")]
        public string SourceId{ get; set; }

        /// <summary>
        /// Source名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceName")]
        public string SourceName{ get; set; }

        /// <summary>
        /// 告警事件码。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Code")]
        public ulong? Code{ get; set; }

        /// <summary>
        /// 告警分类。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Category")]
        public string Category{ get; set; }

        /// <summary>
        /// 告警消息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        public string Message{ get; set; }

        /// <summary>
        /// 更新时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastModifiedTime")]
        public ulong? LastModifiedTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SourceId", this.SourceId);
            this.SetParamSimple(map, prefix + "SourceName", this.SourceName);
            this.SetParamSimple(map, prefix + "Code", this.Code);
            this.SetParamSimple(map, prefix + "Category", this.Category);
            this.SetParamSimple(map, prefix + "Message", this.Message);
            this.SetParamSimple(map, prefix + "LastModifiedTime", this.LastModifiedTime);
        }
    }
}

