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

    public class CreateTagResultItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 标签名称（回填请求入参 Tags[].Name）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagName")]
        public string TagName{ get; set; }

        /// <summary>
        /// 标签 ID；Result=1 时非 0，Result=2 时为 0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagId")]
        public string TagId{ get; set; }

        /// <summary>
        /// 处理结果状态码；1-成功（含同名复用），2-失败
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Result")]
        public long? Result{ get; set; }

        /// <summary>
        /// 是否本次新增；true-本次新建，false-同名已存在复用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsNewAdd")]
        public bool? IsNewAdd{ get; set; }

        /// <summary>
        /// 失败错误码（Result=2 时非空）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorCode")]
        public string ErrorCode{ get; set; }

        /// <summary>
        /// 失败错误文案（Result=2 时非空）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorMessage")]
        public string ErrorMessage{ get; set; }

        /// <summary>
        /// 该标签下的标签值创建结果（顺序与请求 Tags[i].TagValues[] 对应）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagValues")]
        public CreateTagValueResultItem[] TagValues{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TagName", this.TagName);
            this.SetParamSimple(map, prefix + "TagId", this.TagId);
            this.SetParamSimple(map, prefix + "Result", this.Result);
            this.SetParamSimple(map, prefix + "IsNewAdd", this.IsNewAdd);
            this.SetParamSimple(map, prefix + "ErrorCode", this.ErrorCode);
            this.SetParamSimple(map, prefix + "ErrorMessage", this.ErrorMessage);
            this.SetParamArrayObj(map, prefix + "TagValues.", this.TagValues);
        }
    }
}

