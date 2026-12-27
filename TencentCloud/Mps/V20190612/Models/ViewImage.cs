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

    public class ViewImage : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>视角类型</p><p>枚举值：</p><ul><li>front： 正视图（必填）</li><li>back： 背视图</li><li>left： 左视图</li><li>right： 右视图</li><li>top： 顶视图</li><li>bottom： 底视图</li><li>left_front： 左前 45 度</li><li>right_front： 右前 45 度</li></ul><p>MultiViewImages 数组长度 2 至 8；必须包含 front 视角；除 front 外至少提供 1 个其他视角；同一 ViewType 不允许重复；每项必须提供 ViewImageUrl。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ViewType")]
        public string ViewType{ get; set; }

        /// <summary>
        /// <p>图片 URL（http/https）。支持 jpeg / jpg / png / webp，要求分辨率大于 128x128、大小小于 10MB；不支持 Base64。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ViewImageUrl")]
        public string ViewImageUrl{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ViewType", this.ViewType);
            this.SetParamSimple(map, prefix + "ViewImageUrl", this.ViewImageUrl);
        }
    }
}

