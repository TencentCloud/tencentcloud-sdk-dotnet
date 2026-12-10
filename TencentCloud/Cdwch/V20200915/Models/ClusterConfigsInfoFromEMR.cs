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

namespace TencentCloud.Cdwch.V20200915.Models
{
    using System.Collections.Generic;

    public class ClusterConfigsInfoFromEMR : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 配置文件名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileName")]
        public string FileName{ get; set; }

        /// <summary>
        /// 配置文件对应的相关属性信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileConf")]
        public string FileConf{ get; set; }

        /// <summary>
        /// 配置文件对应的其他属性信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyConf")]
        public string KeyConf{ get; set; }

        /// <summary>
        /// 配置文件的内容，base64编码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriParam")]
        public string OriParam{ get; set; }

        /// <summary>
        /// 用于表示当前配置文件是不是有过修改后没有重启，提醒用户需要重启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedRestart")]
        public long? NeedRestart{ get; set; }

        /// <summary>
        /// 保存配置文件的路径
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilePath")]
        public string FilePath{ get; set; }

        /// <summary>
        /// 节点级配置的ip，当ConfigLevel取值为node时，此参数必选；
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ip")]
        public string Ip{ get; set; }

        /// <summary>
        /// 可选参数，参数取值：node,cluster; node: 节点级参数配置，cluster: 实例级参数配置；
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigLevel")]
        public string ConfigLevel{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FileName", this.FileName);
            this.SetParamSimple(map, prefix + "FileConf", this.FileConf);
            this.SetParamSimple(map, prefix + "KeyConf", this.KeyConf);
            this.SetParamSimple(map, prefix + "OriParam", this.OriParam);
            this.SetParamSimple(map, prefix + "NeedRestart", this.NeedRestart);
            this.SetParamSimple(map, prefix + "FilePath", this.FilePath);
            this.SetParamSimple(map, prefix + "Ip", this.Ip);
            this.SetParamSimple(map, prefix + "ConfigLevel", this.ConfigLevel);
        }
    }
}

