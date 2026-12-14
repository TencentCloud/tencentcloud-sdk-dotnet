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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class PreExecuteFileSetting : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>脚本在COS上路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Path")]
        public string Path{ get; set; }

        /// <summary>
        /// <p>执行脚本参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Args")]
        public string Args{ get; set; }

        /// <summary>
        /// <p>COS的Bucket名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bucket")]
        public string Bucket{ get; set; }

        /// <summary>
        /// <p>COS的Region名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// <p>COS的Domain数据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// <p>执行顺序</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunOrder")]
        public long? RunOrder{ get; set; }

        /// <summary>
        /// <p>resourceAfter（资源申请完成、主机初始化完成后）、clusterBefore（软件安装完成后、集群启动前）、clusterAfter（集群启动完成后）、serviceBefore（节点销毁（缩容）流程中）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WhenRun")]
        public string WhenRun{ get; set; }

        /// <summary>
        /// <p>脚本文件名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosFileName")]
        public string CosFileName{ get; set; }

        /// <summary>
        /// <p>脚本的cos地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosFileURI")]
        public string CosFileURI{ get; set; }

        /// <summary>
        /// <p>cos的SecretId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosSecretId")]
        public string CosSecretId{ get; set; }

        /// <summary>
        /// <p>Cos的SecretKey</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosSecretKey")]
        public string CosSecretKey{ get; set; }

        /// <summary>
        /// <p>cos的appid</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public string AppId{ get; set; }

        /// <summary>
        /// <p>备注</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// <p>节点类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeTypes")]
        public string[] NodeTypes{ get; set; }

        /// <summary>
        /// <p>脚本执行规则</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailurePolicy")]
        public string FailurePolicy{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Path", this.Path);
            this.SetParamSimple(map, prefix + "Args", this.Args);
            this.SetParamSimple(map, prefix + "Bucket", this.Bucket);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "RunOrder", this.RunOrder);
            this.SetParamSimple(map, prefix + "WhenRun", this.WhenRun);
            this.SetParamSimple(map, prefix + "CosFileName", this.CosFileName);
            this.SetParamSimple(map, prefix + "CosFileURI", this.CosFileURI);
            this.SetParamSimple(map, prefix + "CosSecretId", this.CosSecretId);
            this.SetParamSimple(map, prefix + "CosSecretKey", this.CosSecretKey);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamArraySimple(map, prefix + "NodeTypes.", this.NodeTypes);
            this.SetParamSimple(map, prefix + "FailurePolicy", this.FailurePolicy);
        }
    }
}

