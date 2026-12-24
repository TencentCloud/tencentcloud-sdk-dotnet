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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class ScheduledTaskPromptBlock : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 块类型：text / resource_link / image / resource（与对话 ChatDataClaw 一致；选表/选指标块暂不支持）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// 文本内容（type=text 时必填非空）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Text")]
        public string Text{ get; set; }

        /// <summary>
        /// 资源 URI（resource_link 块必填；为临时签名 URL，后端按 Name 与 Files 匹配转存稳定引用、执行时现签；纯外链原样存储，失效风险由调用方自担）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uri")]
        public string Uri{ get; set; }

        /// <summary>
        /// 资源名（原始文件名；resource_link/image 块与 Files.Name 匹配的关键键）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 展示标题（可空）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Title")]
        public string Title{ get; set; }

        /// <summary>
        /// MIME 类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MimeType")]
        public string MimeType{ get; set; }

        /// <summary>
        /// 前端 _meta 扁平结构的 JSON 字符串透传（含 base64 内嵌图片等；后端不解析、原样存储与回放）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetaJson")]
        public string MetaJson{ get; set; }

        /// <summary>
        /// <p>选表块服务端字段：Catalog 来源（仅 uri=databuddy://table/... 有意义；仅供后端绑定分析空间，不透传 ACP）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogSource")]
        public string CatalogSource{ get; set; }

        /// <summary>
        /// <p>选表块服务端字段：直连数据源连接 ID（与 CatalogSource 配套；仅供后端绑定分析空间，不透传 ACP）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionId")]
        public string ConnectionId{ get; set; }

        /// <summary>
        /// <p>选指标块服务端字段：指标模型 ID（非表 uri 的 resource_link 块；仅供后端写入分析空间，不透传 ACP）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Text", this.Text);
            this.SetParamSimple(map, prefix + "Uri", this.Uri);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Title", this.Title);
            this.SetParamSimple(map, prefix + "MimeType", this.MimeType);
            this.SetParamSimple(map, prefix + "MetaJson", this.MetaJson);
            this.SetParamSimple(map, prefix + "CatalogSource", this.CatalogSource);
            this.SetParamSimple(map, prefix + "ConnectionId", this.ConnectionId);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
        }
    }
}

