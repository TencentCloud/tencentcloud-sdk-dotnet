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

namespace TencentCloud.Oceanus.V20190422.Models
{
    using System.Collections.Generic;

    public class CreateVariableRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>变量名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>变量值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Value")]
        public string Value{ get; set; }

        /// <summary>
        /// <p>变量类型  1：显式   2：隐藏</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// <p>描述信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// <p>工作空间 SerialId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkSpaceId")]
        public string WorkSpaceId{ get; set; }

        /// <summary>
        /// <p>变量值类型</p><p>枚举值：</p><ul><li>0： 自定义变量</li><li>1： 凭据值</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValueType")]
        public long? ValueType{ get; set; }

        /// <summary>
        /// <p>凭据所在地域</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretRegion")]
        public string SecretRegion{ get; set; }

        /// <summary>
        /// <p>凭据名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretName")]
        public string SecretName{ get; set; }

        /// <summary>
        /// <p>凭据版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretVersionId")]
        public string SecretVersionId{ get; set; }

        /// <summary>
        /// <p>凭据值md5</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretValueMd5")]
        public string SecretValueMd5{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Value", this.Value);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "WorkSpaceId", this.WorkSpaceId);
            this.SetParamSimple(map, prefix + "ValueType", this.ValueType);
            this.SetParamSimple(map, prefix + "SecretRegion", this.SecretRegion);
            this.SetParamSimple(map, prefix + "SecretName", this.SecretName);
            this.SetParamSimple(map, prefix + "SecretVersionId", this.SecretVersionId);
            this.SetParamSimple(map, prefix + "SecretValueMd5", this.SecretValueMd5);
        }
    }
}

