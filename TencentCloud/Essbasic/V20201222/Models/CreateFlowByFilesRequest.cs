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

namespace TencentCloud.Essbasic.V20201222.Models
{
    using System.Collections.Generic;

    public class CreateFlowByFilesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 调用方信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Caller")]
        public Caller Caller{ get; set; }

        /// <summary>
        /// 流程创建信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowInfo")]
        public FlowInfo FlowInfo{ get; set; }

        /// <summary>
        /// 文件资源列表 (支持多文件)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileIds")]
        public string[] FileIds{ get; set; }

        /// <summary>
        /// 自定义流程id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomId")]
        public string CustomId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Caller.", this.Caller);
            this.SetParamObj(map, prefix + "FlowInfo.", this.FlowInfo);
            this.SetParamArraySimple(map, prefix + "FileIds.", this.FileIds);
            this.SetParamSimple(map, prefix + "CustomId", this.CustomId);
        }
    }
}

