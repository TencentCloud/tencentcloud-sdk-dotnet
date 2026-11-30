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

namespace TencentCloud.Emr.V20190103.Models
{
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using TencentCloud.Common;

    public class PreScaleInScriptConfig : AbstractModel
    {
        
        /// <summary>
        /// <p>缩容前脚本来源。取值：Custom 使用调用方传入的自定义脚本；Inherit 继承节点组配置的缩容前脚本（默认，空字符串按 Inherit 处理）。</p>
        /// </summary>
        [JsonProperty("ScriptType")]
        public string ScriptType{ get; set; }

        /// <summary>
        /// <p>Base64 编码的缩容前脚本内容。ScriptType 为 Custom 时必填，解码后大小不超过 16KB；Inherit 模式下忽略。</p>
        /// </summary>
        [JsonProperty("Script")]
        public string Script{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ScriptType", this.ScriptType);
            this.SetParamSimple(map, prefix + "Script", this.Script);
        }
    }
}

