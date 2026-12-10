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

namespace TencentCloud.Dataagent.V20250513.Models
{
    using System.Collections.Generic;

    public class ModifyUserAuthorityRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 分为知识库knowledge、数据源datasource、自定义场景scene
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Module")]
        public string Module{ get; set; }

        /// <summary>
        /// 对象id,分为知识库id、数据源id、场景id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ObjectId")]
        public string ObjectId{ get; set; }

        /// <summary>
        /// 作用范围：1仅自己使用，2指定用户，0全员
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UseScope")]
        public long? UseScope{ get; set; }

        /// <summary>
        /// 可使用的用户列表，UseScope=0/1,取值为[]
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorityUins")]
        public string[] AuthorityUins{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Module", this.Module);
            this.SetParamSimple(map, prefix + "ObjectId", this.ObjectId);
            this.SetParamSimple(map, prefix + "UseScope", this.UseScope);
            this.SetParamArraySimple(map, prefix + "AuthorityUins.", this.AuthorityUins);
        }
    }
}

