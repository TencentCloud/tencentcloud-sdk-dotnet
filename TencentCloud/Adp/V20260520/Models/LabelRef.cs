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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class LabelRef : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>标签 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelId")]
        public string LabelId{ get; set; }

        /// <summary>
        /// <p>标签名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelName")]
        public string LabelName{ get; set; }

        /// <summary>
        /// <p>标签标准词 ID 列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelTermIdList")]
        public string[] LabelTermIdList{ get; set; }

        /// <summary>
        /// <p>标签标准词列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelTermList")]
        public string[] LabelTermList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LabelId", this.LabelId);
            this.SetParamSimple(map, prefix + "LabelName", this.LabelName);
            this.SetParamArraySimple(map, prefix + "LabelTermIdList.", this.LabelTermIdList);
            this.SetParamArraySimple(map, prefix + "LabelTermList.", this.LabelTermList);
        }
    }
}

