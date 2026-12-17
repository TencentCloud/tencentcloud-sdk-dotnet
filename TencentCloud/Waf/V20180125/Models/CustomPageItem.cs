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

namespace TencentCloud.Waf.V20180125.Models
{
    using System.Collections.Generic;

    public class CustomPageItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>自定义页面ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public string ID{ get; set; }

        /// <summary>
        /// <p>页面名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>拦截或响应</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>系统默认或自定义</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }

        /// <summary>
        /// <p>响应码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// <p>HTTP返回的Content-Type，可选的为application/json、application/html、text/html</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContentType")]
        public string ContentType{ get; set; }

        /// <summary>
        /// <p>自定义页面的HTML代码，长度不能超过10240个字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Html")]
        public string Html{ get; set; }

        /// <summary>
        /// <p>自定义头部信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomHeaders")]
        public CustomHeader[] CustomHeaders{ get; set; }

        /// <summary>
        /// <p>0待审核，1审核通过，2审核拒绝</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public ulong? Mode{ get; set; }

        /// <summary>
        /// <p>页面描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>页面的引用次数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageRuleCount")]
        public ulong? PageRuleCount{ get; set; }

        /// <summary>
        /// <p>插入时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>标签信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagInfos")]
        public TagInfo[] TagInfos{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ContentType", this.ContentType);
            this.SetParamSimple(map, prefix + "Html", this.Html);
            this.SetParamArrayObj(map, prefix + "CustomHeaders.", this.CustomHeaders);
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "PageRuleCount", this.PageRuleCount);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamArrayObj(map, prefix + "TagInfos.", this.TagInfos);
        }
    }
}

