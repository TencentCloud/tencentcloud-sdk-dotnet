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

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class DropDMSDatabaseRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 数据库名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 是否删除数据
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeleteData")]
        public bool? DeleteData{ get; set; }

        /// <summary>
        /// 是否级联删除
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cascade")]
        public bool? Cascade{ get; set; }

        /// <summary>
        /// 数据源连接名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasourceConnectionName")]
        public string DatasourceConnectionName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "DeleteData", this.DeleteData);
            this.SetParamSimple(map, prefix + "Cascade", this.Cascade);
            this.SetParamSimple(map, prefix + "DatasourceConnectionName", this.DatasourceConnectionName);
        }
    }
}

