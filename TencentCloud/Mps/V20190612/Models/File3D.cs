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

    public class File3D : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>文件类型</p><p>枚举值：</p><ul><li>OBJ： 3D 通用交换格式（Wavefront OBJ）</li><li>OBJ_ZIP： OBJ 打包 ZIP（内含 obj、mtl 与贴图）</li><li>GLB： glTF 2.0 二进制</li><li>FBX： Autodesk FBX，仅 Submit 指定 ResultFormat=FBX 时返回</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>文件下载 URL（临时签名，TTL 一般 24h）。若 Submit 传了 StoreCosParam 或默认转存成功，会改写为转存后的 COS URL。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// <p>预览图 URL（若有）。OBJ / GLB 主产物会携带；FBX / OBJ_ZIP 不携带。转存后同样会改写为 COS URL。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreviewImageUrl")]
        public string PreviewImageUrl{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamSimple(map, prefix + "PreviewImageUrl", this.PreviewImageUrl);
        }
    }
}

