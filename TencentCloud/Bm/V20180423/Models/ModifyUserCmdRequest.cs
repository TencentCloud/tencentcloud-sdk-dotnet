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

namespace TencentCloud.Bm.V20180423.Models
{
    using System.Collections.Generic;

    public class ModifyUserCmdRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 待修改的脚本ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CmdId")]
        public string CmdId{ get; set; }

        /// <summary>
        /// 待修改的脚本名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Alias")]
        public string Alias{ get; set; }

        /// <summary>
        /// 脚本适用的操作系统类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OsType")]
        public string OsType{ get; set; }

        /// <summary>
        /// 待修改的脚本内容，必须经过base64编码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public string Content{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CmdId", this.CmdId);
            this.SetParamSimple(map, prefix + "Alias", this.Alias);
            this.SetParamSimple(map, prefix + "OsType", this.OsType);
            this.SetParamSimple(map, prefix + "Content", this.Content);
        }
    }
}

