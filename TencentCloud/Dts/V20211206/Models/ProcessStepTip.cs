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

namespace TencentCloud.Dts.V20211206.Models
{
    using System.Collections.Generic;

    public class ProcessStepTip : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>提示信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        public string Message{ get; set; }

        /// <summary>
        /// <p>解决方案</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Solution")]
        public string Solution{ get; set; }

        /// <summary>
        /// <p>文档提示</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HelpDoc")]
        public string HelpDoc{ get; set; }

        /// <summary>
        /// <p>检查项 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckItemId")]
        public long? CheckItemId{ get; set; }

        /// <summary>
        /// <p>检查项名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckItemName")]
        public string CheckItemName{ get; set; }

        /// <summary>
        /// <p>conductor 检查类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckItemType")]
        public string CheckItemType{ get; set; }

        /// <summary>
        /// <p>检查项状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>是否允许跳过</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Skippable")]
        public bool? Skippable{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Message", this.Message);
            this.SetParamSimple(map, prefix + "Solution", this.Solution);
            this.SetParamSimple(map, prefix + "HelpDoc", this.HelpDoc);
            this.SetParamSimple(map, prefix + "CheckItemId", this.CheckItemId);
            this.SetParamSimple(map, prefix + "CheckItemName", this.CheckItemName);
            this.SetParamSimple(map, prefix + "CheckItemType", this.CheckItemType);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Skippable", this.Skippable);
        }
    }
}

