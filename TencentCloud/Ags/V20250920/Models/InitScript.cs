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

namespace TencentCloud.Ags.V20250920.Models
{
    using System.Collections.Generic;

    public class InitScript : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>脚本内容类型。可选值为 powershell、python。未配置时默认为 powershell。使用 python 时，镜像需预装 Python 3。</p><p>枚举值：</p><ul><li>powershell： 脚本内容为powershell，不填写即为默认powershell</li><li>python： 脚本内容为python</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>UTF-8 编码的脚本正文，最大 32 KiB（32,768 字节），不能包含空字符（NUL）。启动实例时显式传入空字符串 &quot;&quot; 可禁用本次脚本。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public string Content{ get; set; }

        /// <summary>
        /// <p>脚本执行的超时时间，单位为秒。取值为 1 至 300 的整数，未配置时默认为 300 秒。</p><p>取值范围：[1, 300]</p><p>单位：秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeoutSeconds")]
        public ulong? TimeoutSeconds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Content", this.Content);
            this.SetParamSimple(map, prefix + "TimeoutSeconds", this.TimeoutSeconds);
        }
    }
}

