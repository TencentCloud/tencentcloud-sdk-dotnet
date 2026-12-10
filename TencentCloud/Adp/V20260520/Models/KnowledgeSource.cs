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

    public class KnowledgeSource : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>是否为大数据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsBigData")]
        public bool? IsBigData{ get; set; }

        /// <summary>
        /// <p>是否为共享知识库</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsShared")]
        public bool? IsShared{ get; set; }

        /// <summary>
        /// <p>知识库名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KbName")]
        public string KbName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "IsBigData", this.IsBigData);
            this.SetParamSimple(map, prefix + "IsShared", this.IsShared);
            this.SetParamSimple(map, prefix + "KbName", this.KbName);
        }
    }
}

