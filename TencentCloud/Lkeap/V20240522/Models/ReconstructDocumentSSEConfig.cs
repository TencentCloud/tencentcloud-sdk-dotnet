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

namespace TencentCloud.Lkeap.V20240522.Models
{
    using System.Collections.Generic;

    public class ReconstructDocumentSSEConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Markdown文件中表格返回的形式<br>0，表格以MD形式返回<br>1，表格以HTML形式返回<br>默认为0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableResultType")]
        public string TableResultType{ get; set; }

        /// <summary>
        /// <p>Markdown文件中图片返回的形式<br>0:markdown中图片以链接形式返回<br>1:markdown中图片只返回图片中提取的文本内容<br>默认是0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MarkdownImageResponseType")]
        public string MarkdownImageResponseType{ get; set; }

        /// <summary>
        /// <p>Markdown文件中是否包含页码信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReturnPageFormat")]
        public bool? ReturnPageFormat{ get; set; }

        /// <summary>
        /// <p>自定义输出页码样式,{{p}}为页码占位符，开启ReturnPageFormat生效。未填默认样式:<page_num>page {{p}}</page_num></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageFormat")]
        public string PageFormat{ get; set; }

        /// <summary>
        /// <p>是否忽略失败页，返回已成功的页数据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IgnoreFailedPage")]
        public bool? IgnoreFailedPage{ get; set; }

        /// <summary>
        /// <p>智能文档解析返回结果的格式</p><p>枚举值：</p><ul><li>0： 只返回全文MD</li><li>1： 只返回每一页的OCR原始Json</li><li>2： 只返回每一页的MD</li><li>3： 返回全文MD + 每一页的OCR原始Json</li><li>4： 返回全文MD + 每一页的MD</li><li>5： 返回全文md，每一页ocr原始json，每一页md</li></ul><p>默认值：3</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultType")]
        public string ResultType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TableResultType", this.TableResultType);
            this.SetParamSimple(map, prefix + "MarkdownImageResponseType", this.MarkdownImageResponseType);
            this.SetParamSimple(map, prefix + "ReturnPageFormat", this.ReturnPageFormat);
            this.SetParamSimple(map, prefix + "PageFormat", this.PageFormat);
            this.SetParamSimple(map, prefix + "IgnoreFailedPage", this.IgnoreFailedPage);
            this.SetParamSimple(map, prefix + "ResultType", this.ResultType);
        }
    }
}

